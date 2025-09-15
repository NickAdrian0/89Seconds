using System.Collections.Generic;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class InstanceCombiner : MonoBehaviour
{
    [Header("Source Meshes")]
    [SerializeField] private List<MeshFilter> listMeshFilter;

    [Header("Target Mesh")]
    [SerializeField] private MeshFilter TargetMesh;

    [ContextMenu("Combine Meshes")]
    private void CombineMesh()
    {
#if UNITY_EDITOR
        if (listMeshFilter == null || listMeshFilter.Count == 0)
        {
            Debug.LogWarning("Nenhum MeshFilter selecionado para combinar.");
            return;
        }

        if (TargetMesh == null)
        {
            Debug.LogWarning("TargetMesh não atribuído.");
            return;
        }

        // Cria array de CombineInstance
        CombineInstance[] combine = new CombineInstance[listMeshFilter.Count];

        for (int i = 0; i < listMeshFilter.Count; i++)
        {
            if (listMeshFilter[i] == null || listMeshFilter[i].sharedMesh == null) continue;

            combine[i].mesh = listMeshFilter[i].sharedMesh;
            combine[i].transform = listMeshFilter[i].transform.localToWorldMatrix;
        }

        // Cria mesh combinada
        Mesh mesh = new Mesh();
        mesh.CombineMeshes(combine);
        TargetMesh.mesh = mesh;

        // Salva a mesh no projeto
        SaveMesh(TargetMesh.sharedMesh, gameObject.name, false, true);

        Debug.Log("<color=#20E7B0>Meshes combinadas com sucesso!</color>");
#endif
    }

#if UNITY_EDITOR
    private static void SaveMesh(Mesh mesh, string name, bool makeNewInstance, bool optimizeMesh)
    {
        string path = EditorUtility.SaveFilePanel("Salvar Mesh Combinada", "Assets/", name, "asset");
        if (string.IsNullOrEmpty(path)) return;

        path = FileUtil.GetProjectRelativePath(path);
        Mesh meshToSave = (makeNewInstance) ? Object.Instantiate(mesh) as Mesh : mesh;

        if (optimizeMesh)
            MeshUtility.Optimize(meshToSave);

        AssetDatabase.CreateAsset(meshToSave, path);
        AssetDatabase.SaveAssets();
    }
#endif
}
