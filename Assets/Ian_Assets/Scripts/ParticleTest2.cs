using System.Collections.Generic;
using UnityEngine;

public class ParticleTest2 : MonoBehaviour
{
    public ParticleSystem ps; // Reference to the ParticleSystem
    private LineRenderer lineRenderer; // LineRenderer for the outline
    private ParticleSystem.Particle[] particles; // Array to hold particles

    public int interpolationSteps = 10; // Number of interpolation steps for smoothness
    public float lineThickness = 0.1f; // Thickness of the line
    public Color lineColor = Color.white; // Color of the line
    public float curveHeight = 0.5f; // Height offset for the curve
    public float noiseScale = 0.5f; // Scale of the noise effect
    public float noiseSpeed = 0.5f; // Speed of noise animation

    private float timeOffset;

    void Start()
    {
        // Create and setup the LineRenderer
        lineRenderer = gameObject.AddComponent<LineRenderer>();
        lineRenderer.loop = true; // Ensure the line loops
        lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
        lineRenderer.startColor = lineColor;
        lineRenderer.endColor = lineColor;
        lineRenderer.startWidth = lineThickness;
        lineRenderer.endWidth = lineThickness;

        // Initialize the particle array
        particles = new ParticleSystem.Particle[ps.main.maxParticles];
    }

    void Update()
    {
        timeOffset += Time.deltaTime * noiseSpeed; // Increment time for noise effect

        // Get the current particles in the system
        int particleCount = ps.GetParticles(particles);

        if (particleCount < 3)
        {
            lineRenderer.positionCount = 0; // Don't draw a line if there are too few particles
            return;
        }

        // Convert particles into 2D positions in the world (XY plane)
        List<Vector2> points2D = new List<Vector2>();
        for (int i = 0; i < particleCount; i++)
        {
            Vector3 particleWorldPos = ps.transform.TransformPoint(particles[i].position);
            points2D.Add(new Vector2(particleWorldPos.x, particleWorldPos.y)); // Keep X and Y
        }

        // Calculate the outermost shape based on noise
        List<Vector2> outerPoints = CalculateOuterShape(points2D);

        // Update the LineRenderer positions with interpolation for smoothness
        int totalPoints = (outerPoints.Count * (interpolationSteps + 1));
        lineRenderer.positionCount = totalPoints;

        int pointIndex = 0;
        for (int i = 0; i < outerPoints.Count; i++)
        {
            Vector2 startPoint = outerPoints[i];
            Vector2 endPoint = outerPoints[(i + 1) % outerPoints.Count]; // Wrap around to the start

            // Determine the control point for curvature
            Vector2 controlPoint;
            if (startPoint.y < 0 && endPoint.y < 0) // Both points are below the center
            {
                controlPoint = (startPoint + endPoint) / 2 - new Vector2(0, curveHeight); // Downward curve
            }
            else
            {
                controlPoint = (startPoint + endPoint) / 2 + new Vector2(0, curveHeight); // Upward curve
            }

            // Interpolate using cubic Bézier curves
            for (int j = 0; j <= interpolationSteps; j++)
            {
                float t = j / (float)interpolationSteps;
                Vector2 bezierPoint = CalculateCubicBezierPoint(t, startPoint, controlPoint, endPoint);
                lineRenderer.SetPosition(pointIndex, new Vector3(bezierPoint.x, bezierPoint.y, ps.transform.position.z));
                pointIndex++;
            }
        }
    }

    // Method to calculate a point on a cubic Bézier curve
    Vector2 CalculateCubicBezierPoint(float t, Vector2 p0, Vector2 p1, Vector2 p2)
    {
        float u = 1 - t;
        float tt = t * t;
        float uu = u * u;

        return uu * p0 + 2 * u * t * p1 + tt * p2;
    }

    // Calculate the outer shape of the particles using noise
    List<Vector2> CalculateOuterShape(List<Vector2> points)
    {
        List<Vector2> outerPoints = new List<Vector2>();
        float radius = 0.5f; // Control how far out we want the noise to affect points

        // Loop through all points to create a noisy outer shape
        foreach (Vector2 point in points)
        {
            // Calculate noise value
            float noiseValue = Mathf.PerlinNoise(point.x * noiseScale, point.y * noiseScale + timeOffset);
            // Scale noise to create a radius effect
            float scaledNoise = (noiseValue - 0.5f) * radius; // Noise range is [0,1], scale it to [-radius, radius]

            // Adjust the point based on noise
            Vector2 noisyPoint = point + scaledNoise * (point.normalized);
            outerPoints.Add(noisyPoint);
        }

        return outerPoints;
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
