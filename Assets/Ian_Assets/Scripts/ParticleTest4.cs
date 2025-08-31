using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParticleTest4 : MonoBehaviour
{
    public ParticleSystem ps; // The ParticleSystem we want to use
    private LineRenderer lineRenderer; // The LineRenderer that will draw the outline
    private ParticleSystem.Particle[] particles; // Array to hold the particles

    public int interpolationSteps = 10; // Number of interpolation steps between hull points
    public float decayRate = 0.95f; // Rate at which disappeared particles decay in the outline

    private List<Vector2> persistentPositions = new List<Vector2>(); // Track persistent particle positions
    private HashSet<int> activeParticleIndices = new HashSet<int>(); // Track indices of current particles

    void Start()
    {
        // Get or add a LineRenderer to the same GameObject
        lineRenderer = gameObject.AddComponent<LineRenderer>();

        // LineRenderer setup
        lineRenderer.startWidth = 0.1f;
        lineRenderer.endWidth = 0.1f;
        lineRenderer.loop = true; // Ensure the line loops
        lineRenderer.positionCount = 0; // Start with no positions

        // Set a visible material and color for the LineRenderer
        lineRenderer.material = new Material(Shader.Find("Legacy Shaders/Particles/Alpha Blended"));
        lineRenderer.startColor = Color.white;
        lineRenderer.endColor = Color.white;

        // Initialize the particle array
        particles = new ParticleSystem.Particle[ps.main.maxParticles];
    }

    void Update()
    {
        // Get the current particles in the system
        int particleCount = ps.GetParticles(particles);

        // Update the persistent list of particle positions
        UpdatePersistentPositions(particleCount);

        // Log the persistent positions
        Debug.Log("Persistent Positions:");
        foreach (var pos in persistentPositions)
        {
            Debug.Log(pos);
        }

        if (persistentPositions.Count < 3)
        {
            lineRenderer.positionCount = 0;  // Don't draw a line if there are too few particles
            return;
        }

        // Calculate the convex hull around the persistent positions
        List<Vector2> hull = CalculateConvexHull(persistentPositions);
        Debug.Log("Convex Hull Points:");
        foreach (var pos in hull)
        {
            Debug.Log(pos);
        }

        // Generate an averaged and smoothed outline based on the convex hull
        List<Vector2> smoothedHull = GenerateSmoothedOutline(hull);
        Debug.Log("Smoothed Hull Points:");
        foreach (var pos in smoothedHull)
        {
            Debug.Log(pos);
        }

        // Generate Catmull-Rom spline points for smooth interpolation
        List<Vector3> splinePoints = GenerateCatmullRomSpline(smoothedHull);
        Debug.Log("Spline Points:");
        foreach (var pos in splinePoints)
        {
            Debug.Log(pos);
        }

        // Update LineRenderer with the spline points
        lineRenderer.positionCount = splinePoints.Count;
        lineRenderer.SetPositions(splinePoints.ToArray());
    }

    // Persistent position management to track particle changes and decay over time
    void UpdatePersistentPositions(int particleCount)
    {
        HashSet<int> currentParticleIndices = new HashSet<int>();
        List<Vector2> newPositions = new List<Vector2>();

        for (int i = 0; i < particleCount; i++)
        {
            Vector3 particleWorldPos = ps.transform.TransformPoint(particles[i].position);
            Vector2 pos2D = new Vector2(particleWorldPos.x, particleWorldPos.y);
            newPositions.Add(pos2D);
            currentParticleIndices.Add(i);
        }

        // Debugging: Print new positions to verify they are correct and changing over time
        Debug.Log("New Positions (Current Frame):");
        foreach (var pos in newPositions)
        {
            Debug.Log(pos);
        }

        // Add new particles to persistent list
        for (int i = 0; i < newPositions.Count; i++)
        {
            if (!activeParticleIndices.Contains(i))
            {
                persistentPositions.Add(newPositions[i]);
            }
        }

        // Remove disappeared particles gradually
        for (int i = persistentPositions.Count - 1; i >= 0; i--)
        {
            if (!currentParticleIndices.Contains(i))
            {
                persistentPositions[i] *= decayRate;
                if (persistentPositions[i].magnitude < 0.001f)
                {
                    persistentPositions.RemoveAt(i);
                }
            }
        }

        // Update active particle indices for tracking
        activeParticleIndices = currentParticleIndices;
    }

    // Jarvis March (Gift Wrapping) Algorithm for calculating convex hull
    List<Vector2> CalculateConvexHull(List<Vector2> points)
    {
        if (points.Count <= 1)
            return points;

        List<Vector2> hull = new List<Vector2>();

        // Step 1: Find the leftmost point
        Vector2 leftmost = points[0];
        foreach (var point in points)
        {
            if (point.x < leftmost.x)
                leftmost = point;
        }

        Vector2 current = leftmost;

        do
        {
            hull.Add(current);
            Vector2 next = points[0];

            foreach (var point in points)
            {
                if (point == current)
                    continue;

                // Calculate cross product to find the next point with a left turn
                float crossProduct = Cross(current, next, point);

                // Check if we found a better candidate
                if (crossProduct > 0 || (crossProduct == 0 && Vector2.Distance(current, point) > Vector2.Distance(current, next)))
                {
                    next = point;
                }
            }

            current = next;
        }
        while (current != leftmost);  // Stop when we reach the starting point

        return hull;
    }

    // Cross product for determining the turn direction
    float Cross(Vector2 O, Vector2 A, Vector2 B)
    {
        return (A.x - O.x) * (B.y - O.y) - (A.y - O.y) * (B.x - O.x);
    }

    // Generate smoothed outline
    List<Vector2> GenerateSmoothedOutline(List<Vector2> hull)
    {
        List<Vector2> smoothed = new List<Vector2>();

        for (int i = 0; i < hull.Count; i++)
        {
            Vector2 startPoint = hull[i];
            Vector2 endPoint = hull[(i + 1) % hull.Count]; // Wrap around to the start

            // Interpolate between startPoint and endPoint
            for (int j = 0; j < interpolationSteps; j++)
            {
                float t = j / (float)interpolationSteps;
                Vector2 interpolatedPoint = Vector2.Lerp(startPoint, endPoint, t);
                smoothed.Add(interpolatedPoint);
            }
        }

        return smoothed;
    }

    // Generate Catmull-Rom spline points for smooth outline
    List<Vector3> GenerateCatmullRomSpline(List<Vector2> points)
    {
        List<Vector3> splinePoints = new List<Vector3>();

        for (int i = 0; i < points.Count; i++)
        {
            Vector2 p0 = points[i == 0 ? points.Count - 1 : i - 1];
            Vector2 p1 = points[i];
            Vector2 p2 = points[(i + 1) % points.Count];
            Vector2 p3 = points[(i + 2) % points.Count];

            for (int j = 0; j < interpolationSteps; j++)
            {
                float t = j / (float)interpolationSteps;
                Vector2 splinePoint = 0.5f * ((2f * p1) + (-p0 + p2) * t + (2f * p0 - 5f * p1 + 4f * p2 - p3) * t * t + (-p0 + 3f * p1 - 3f * p2 + p3) * t * t * t);
                splinePoints.Add(new Vector3(splinePoint.x, splinePoint.y, ps.transform.position.z));
            }
        }

        return splinePoints;
    }
}
