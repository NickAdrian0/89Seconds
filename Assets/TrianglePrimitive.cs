#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
#endif

public class TrianglePrimitive
{
#if UNITY_EDITOR
    private static Mesh CreateMesh()
    {
        Vector3[] vertices = {
            // Base
            new Vector3(-0.5f, -0.5f, 0),
            new Vector3(0.5f, -0.5f, 0),
            new Vector3(0f, -0.5f, 0.5f),

            // Topo
            new Vector3(-0.5f, 0.5f, 0),
            new Vector3(0.5f, 0.5f, 0),
            new Vector3(0f, 0.5f, 0.5f),

            // Lado 1
            new Vector3(-0.5f, -0.5f, 0),
            new Vector3(0f, -0.5f, 0.5f),
            new Vector3(0f, 0.5f, 0.5f),
            new Vector3(-0.5f, 0.5f, 0),

            // Lado 2
            new Vector3(0.5f, -0.5f, 0),
            new Vector3(-0.5f, -0.5f, 0),
            new Vector3(-0.5f, 0.5f, 0),
            new Vector3(0.5f, 0.5f, 0),

            // Lado 3
            new Vector3(0f, -0.5f, 0.5f),
            new Vector3(0.5f, -0.5f, 0),
            new Vector3(0.5f, 0.5f, 0),
            new Vector3(0f, 0.5f, 0.5f)
        };

        Vector2[] uv = {
            // Base
            new Vector2(0,0),
            new Vector2(1,0),
            new Vector2(0.5f,1),

            // Topo
            new Vector2(0,0),
            new Vector2(1,0),
            new Vector2(0.5f,1),

            // Lado 1
            new Vector2(0,0),
            new Vector2(1,0),
            new Vector2(1,1),
            new Vector2(0,1),

            // Lado 2
            new Vector2(0,0),
            new Vector2(1,0),
            new Vector2(1,1),
            new Vector2(0,1),

            // Lado 3
            new Vector2(0,0),
            new Vector2(1,0),
            new Vector2(1,1),
            new Vector2(0,1)
        };

        int[] triangles = {
            // Base
            0,1,2,
            // Topo
            5,4,3,

            // Lado 1
            6,7,8,
            8,9,6,

            // Lado 2
            10,11,12,
            12,13,10,

            // Lado 3
            14,15,16,
            16,17,14
        };

        var mesh = new Mesh();
        mesh.name = "TrianglePrism";
        mesh.vertices = vertices;
        mesh.uv = uv;
        mesh.triangles = triangles;

        // Normais flat
        Vector3[] flatNormals = new Vector3[mesh.vertexCount];
        for (int i = 0; i < triangles.Length; i += 3)
        {
            int i0 = triangles[i];
            int i1 = triangles[i + 1];
            int i2 = triangles[i + 2];

            Vector3 v0 = vertices[i0];
            Vector3 v1 = vertices[i1];
            Vector3 v2 = vertices[i2];

            Vector3 normal = Vector3.Cross(v1 - v0, v2 - v0).normalized;
            flatNormals[i0] = flatNormals[i1] = flatNormals[i2] = normal;
        }
        mesh.normals = flatNormals;

        mesh.RecalculateBounds();
        mesh.RecalculateTangents();

        return mesh;
    }

    private static GameObject CreateObject()
    {
        var obj = new GameObject("Triangle Prism");
        var mesh = CreateMesh();
        var filter = obj.AddComponent<MeshFilter>();
        var renderer = obj.AddComponent<MeshRenderer>();
        var collider = obj.AddComponent<MeshCollider>();

        filter.sharedMesh = mesh;
        collider.sharedMesh = mesh;

        // aqui você pode aplicar o SEU material não metálico
        // renderer.sharedMaterial = seuMaterial;

        return obj;
    }

    [MenuItem("GameObject/3D Object/Triangle Prism", false, 0)]
    public static void Create()
    {
        CreateObject();
    }
#endif
}
