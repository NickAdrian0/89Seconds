using UnityEngine;
using System.Collections.Generic;

[ExecuteAlways]
public class RuntimeOptimizer : MonoBehaviour
{
    [Header("Configurações Gerais")]
    [Tooltip("Percentual do mesh original a ser mantido (1 = sem redução, 0.5 = metade dos triângulos)")]
    [Range(0.1f, 1f)]
    public float quality = 0.5f;

    [Tooltip("Ativa otimização automática de todos os objetos da Unity na cena no Start")]
    public bool autoOptimizeScene = true;

    [Header("Otimização por objeto")]
    [Tooltip("Se falso, este objeto não será simplificado")]
    public bool enableOptimization = true;

    private Mesh originalMesh;
    private MeshFilter mf;

    void Start()
    {
        mf = GetComponent<MeshFilter>();
        if (mf == null) return;

        // Substitui Plane por Quad
        if (mf.sharedMesh != null && mf.sharedMesh.name.ToLower().Contains("plane"))
        {
            ReplacePlaneWithQuad();
        }

        originalMesh = mf.sharedMesh;

        if (autoOptimizeScene && enableOptimization)
            OptimizeMesh();
    }

    /// <summary>
    /// Substitui Plane por Quad
    /// </summary>
    private void ReplacePlaneWithQuad()
    {
        MeshRenderer mr = GetComponent<MeshRenderer>();
        GameObject quad = GameObject.CreatePrimitive(PrimitiveType.Quad);

        // Mantém transform e material
        quad.transform.position = transform.position;
        quad.transform.rotation = transform.rotation;
        quad.transform.localScale = transform.localScale;

        if (mr != null)
            quad.GetComponent<MeshRenderer>().sharedMaterial = mr.sharedMaterial;

        // Substitui o mesh no MeshFilter
        mf.sharedMesh = quad.GetComponent<MeshFilter>().sharedMesh;

        // Remove objeto temporário
        DestroyImmediate(quad);
    }

    /// <summary>
    /// Aplica simplificação do mesh neste objeto
    /// </summary>
    public void OptimizeMesh()
    {
        if (!enableOptimization || mf == null || originalMesh == null) return;

        // Cria uma cópia para não alterar o asset original
        Mesh optimizedMesh = Instantiate(originalMesh);

        SimplifyMesh(optimizedMesh, quality);

        // Substitui o mesh no MeshFilter
        mf.mesh = optimizedMesh;
    }

    /// <summary>
    /// Redução simples de triângulos
    /// </summary>
    private void SimplifyMesh(Mesh mesh, float quality)
    {
        if (quality >= 0.99f) return;

        int[] tris = mesh.triangles;
        int targetCount = Mathf.RoundToInt(tris.Length * quality / 3) * 3;

        if (targetCount < 3) return;

        int[] newTris = new int[targetCount];
        System.Array.Copy(tris, newTris, targetCount);

        mesh.triangles = newTris;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
    }

    /// <summary>
    /// Restaura o mesh original
    /// </summary>
    public void RestoreOriginalMesh()
    {
        if (mf != null && originalMesh != null)
        {
            mf.mesh = originalMesh;
        }
    }
}
