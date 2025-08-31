using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParticleTest : MonoBehaviour
{
    public ParticleSystem ps;  // The ParticleSystem we want to use
    private LineRenderer lineRenderer;     // The LineRenderer that will draw the outline
    private ParticleSystem.Particle[] particles;  // Array to hold the particles

    public int interpolationSteps = 10; // Number of interpolation steps between hull points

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
        lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
        lineRenderer.startColor = Color.white;
        lineRenderer.endColor = Color.white;

        // Initialize the particle array
        particles = new ParticleSystem.Particle[ps.main.maxParticles];
    }

    void Update()
    {
        // Get the current particles in the system
        int particleCount = ps.GetParticles(particles);
        Debug.Log("Number of particles: " + particleCount);

        if (particleCount < 3)
        {
            lineRenderer.positionCount = 0;  // Don't draw a line if there are too few particles
            return;
        }

        // Convert particles into 2D positions in the world (XY plane)
        List<Vector2> points2D = new List<Vector2>();
        for (int i = 0; i < particleCount; i++)
        {
            // Get the world position of each particle
            Vector3 particleWorldPos = ps.transform.TransformPoint(particles[i].position);
            points2D.Add(new Vector2(particleWorldPos.x, particleWorldPos.y));  // Using XY plane (keep X and Y)
        }

        // Calculate the convex hull around the points
        List<Vector2> hull = CalculateConvexHull(points2D);
        Debug.Log("Number of points in the convex hull: " + hull.Count);

        // Set positions in the LineRenderer with interpolation for smoothness
        int totalPoints = hull.Count * interpolationSteps;
        lineRenderer.positionCount = totalPoints;

        int pointIndex = 0;
        for (int i = 0; i < hull.Count; i++)
        {
            Vector2 startPoint = hull[i];
            Vector2 endPoint = hull[(i + 1) % hull.Count]; // Wrap around to the start

            // Interpolate between startPoint and endPoint
            for (int j = 0; j < interpolationSteps; j++)
            {
                float t = j / (float)interpolationSteps;
                Vector2 interpolatedPoint = Vector2.Lerp(startPoint, endPoint, t);
                lineRenderer.SetPosition(pointIndex, new Vector3(interpolatedPoint.x, interpolatedPoint.y, ps.transform.position.z));
                pointIndex++;
            }
        }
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
}
