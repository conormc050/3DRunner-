using UnityEngine;
using UnityEngine.Splines;

[RequireComponent(typeof(SplineContainer))]
[RequireComponent(typeof(LineRenderer))]
public class RailVisual : MonoBehaviour
{
    public int segments = 50;
    private SplineContainer spline;
    private LineRenderer line;

    void Awake()
    {
        spline = GetComponent<SplineContainer>();
        line = GetComponent<LineRenderer>();

        line.widthMultiplier = 0.05f;
        line.material = new Material(Shader.Find("Sprites/Default"));
        line.startColor = line.endColor = Color.yellow;
    }

    void Update()
    {
        if (spline == null || line == null) return;

        line.positionCount = segments + 1;

        for (int i = 0; i <= segments; i++)
        {
            float t = i / (float)segments;
            line.SetPosition(i, (Vector3)spline.EvaluatePosition(t));
        }
    }
}
