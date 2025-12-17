using UnityEngine;

[RequireComponent(typeof(MeshFilter))]
public class MeshBender : MonoBehaviour
{
    [Range(0f, 1f)] public float bendAmount = 0f;
    public float bendRadius = 5f;

    private Mesh bentMesh;
    private Mesh originalMesh;

    void Start()
    {
        originalMesh = GetComponent<MeshFilter>().mesh;
        bentMesh = Instantiate(originalMesh);
        GetComponent<MeshFilter>().mesh = bentMesh;
    }

    void BendMesh()
    {
        Vector3[] vertices = originalMesh.vertices;
        Vector3[] bentVertices = new Vector3[vertices.Length];

        for (int i = 0; i < vertices.Length; i++)
        {
            Vector3 v = vertices[i];

            float bendFactor = bendAmount * v.x / bendRadius;

            float z = Mathf.Sin(bendFactor) * bendRadius;
            float y = v.y;
            float x = Mathf.Cos(bendFactor) * bendRadius - bendRadius;

            bentVertices[i] = new Vector3(x, y, z);
        }

        bentMesh.vertices = bentVertices;
        bentMesh.RecalculateNormals();
        bentMesh.RecalculateBounds();
    }

    void Update()
    {
        BendMesh();
    }
}
