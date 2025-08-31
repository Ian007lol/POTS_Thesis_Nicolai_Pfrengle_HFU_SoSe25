using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParticleTest3 : MonoBehaviour
{
    public ParticleSystem ps;  // The ParticleSystem we want to use
    private LineRenderer lineRenderer;     // The LineRenderer that will draw the outline
    private ParticleSystem.Particle[] particles;  // Array to hold the particles

    public int splineResolution = 10; // Number of points per spline segment for smoothness
    public float averagingRange = 1.0f; // Range for averaging positions of outmost particles

    void Start()
    {
        // Get or add a LineRenderer to the same GameObject
        lineRenderer = gameObject.AddComponent<LineRenderer>();

        // LineRenderer setup
        lineRenderer.startWidth = 0.1f;
        lineRenderer.endWidth = 0.1f;
        lineRenderer.loop = true; // Ensure the line loops
        lineRenderer.positionCount = 0; // Start with no positions
        lineRenderer.sortingOrder = 1;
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

        if (particleCount < 3)
        {
            lineRenderer.positionCount = 0;  // Don't draw a line if there are too few particles
            return;
        }

        // Convert particles into 2D positions in the world (XY plane)
        List<Vector2> points2D = new List<Vector2>();
        for (int i = 0; i < particleCount; i++)
        {
            Vector3 particleWorldPos = ps.transform.TransformPoint(particles[i].position);
            points2D.Add(new Vector2(particleWorldPos.x, particleWorldPos.y));
        }

        // Calculate the convex hull around the points
        List<Vector2> hull = CalculateConvexHull(points2D);

        // Generate an averaged and smoothed outline based on the convex hull
        List<Vector2> smoothedHull = GenerateSmoothedOutline(hull);

        // Generate Catmull-Rom spline points for smooth interpolation
        List<Vector3> splinePoints = GenerateCatmullRomSpline(smoothedHull);

        // Update LineRenderer with the spline points
        lineRenderer.positionCount = splinePoints.Count;
        lineRenderer.SetPositions(splinePoints.ToArray());
    }

    List<Vector2> GenerateSmoothedOutline(List<Vector2> hull)
    {
        List<Vector2> smoothedHull = new List<Vector2>();

        for (int i = 0; i < hull.Count; i++)
        {
            Vector2 currentPoint = hull[i];
            Vector2 avgPoint = Vector2.zero;
            int count = 0;

            // Average points within the defined range
            for (int j = -1; j <= 1; j++)
            {
                int index = (i + j + hull.Count) % hull.Count;
                if (Vector2.Distance(currentPoint, hull[index]) <= averagingRange)
                {
                    avgPoint += hull[index];
                    count++;
                }
            }

            avgPoint /= count;  // Calculate the average
            smoothedHull.Add(avgPoint);
        }

        return smoothedHull;
    }

    List<Vector3> GenerateCatmullRomSpline(List<Vector2> points)
    {
        List<Vector3> splinePoints = new List<Vector3>();

        for (int i = 0; i < points.Count; i++)
        {
            // Get the four control points for Catmull-Rom Spline (looping)
            Vector2 p0 = points[(i - 1 + points.Count) % points.Count];
            Vector2 p1 = points[i];
            Vector2 p2 = points[(i + 1) % points.Count];
            Vector2 p3 = points[(i + 2) % points.Count];

            // Generate points along the Catmull-Rom curve between p1 and p2
            for (int j = 0; j < splineResolution; j++)
            {
                float t = j / (float)splineResolution;
                Vector2 splinePoint = CatmullRom(p0, p1, p2, p3, t);
                splinePoints.Add(new Vector3(splinePoint.x, splinePoint.y, ps.transform.position.z));
            }
        }

        return splinePoints;
    }

    Vector2 CatmullRom(Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, float t)
    {
        // Catmull-Rom Spline formula
        float t2 = t * t;
        float t3 = t2 * t;

        float x = 0.5f * ((2.0f * p1.x) +
                          (-p0.x + p2.x) * t +
                          (2.0f * p0.x - 5.0f * p1.x + 4.0f * p2.x - p3.x) * t2 +
                          (-p0.x + 3.0f * p1.x - 3.0f * p2.x + p3.x) * t3);

        float y = 0.5f * ((2.0f * p1.y) +
                          (-p0.y + p2.y) * t +
                          (2.0f * p0.y - 5.0f * p1.y + 4.0f * p2.y - p3.y) * t2 +
                          (-p0.y + 3.0f * p1.y - 3.0f * p2.y + p3.y) * t3);

        return new Vector2(x, y);
    }

    List<Vector2> CalculateConvexHull(List<Vector2> points)
    {
        if (points.Count <= 1)
            return points;

        List<Vector2> hull = new List<Vector2>();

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

                float crossProduct = Cross(current, next, point);

                if (crossProduct > 0 || (crossProduct == 0 && Vector2.Distance(current, point) > Vector2.Distance(current, next)))
                {
                    next = point;
                }
            }

            current = next;
        }
        while (current != leftmost);

        return hull;
    }

    float Cross(Vector2 O, Vector2 A, Vector2 B)
    {
        return (A.x - O.x) * (B.y - O.y) - (A.y - O.y) * (B.x - O.x);
    }
}
