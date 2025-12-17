using UnityEngine;
using UnityEngine.Splines;
using Unity.Mathematics;
using static Unity.Mathematics.math; 

[RequireComponent(typeof(SplineContainer))]
public class Rail : MonoBehaviour
{
    private SplineContainer spline;
    public int samples = 50;

    void Awake()
    {
        spline = GetComponent<SplineContainer>();
    }

    public float GetClosestT(Vector3 position, out Vector3 closestPoint)
    {
        var splineData = spline.Spline;
        float closestT = 0f;
        float closestDist = float.MaxValue;
        closestPoint = Vector3.zero;

        int samples = 50; 
        for (int i = 0; i <= samples; i++)
        {
            float t = i / (float)samples;
            float3 p = spline.EvaluatePosition(t);
            float dist = Vector3.Distance(position, (Vector3)p);
            if (dist < closestDist)
            {
                closestDist = dist;
                closestT = t;
                closestPoint = (Vector3)p;
            }
        }

        return closestT;
    }

    public Vector3 GetPosition(float t)
    {
        return (Vector3)spline.EvaluatePosition(t);
    }

    public Vector3 GetTangent(float t)
    {
        float3 tangent = spline.EvaluateTangent(t);
        return ((Vector3)normalize(tangent));
    }

    public SplineContainer GetSpline() => spline;
}
