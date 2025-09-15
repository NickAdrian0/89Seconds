using UnityEngine;
using System.Collections.Generic;

[ExecuteAlways]
public class SceneOptimized : MonoBehaviour
{
    [Header("Configurações")]
    public bool autoOptimizeScene = true;

    private static readonly Vector3[] directions = {
        Vector3.forward, Vector3.back,
        Vector3.up, Vector3.down,
        Vector3.right, Vector3.left
    };

    private Dictionary<Material, GameObject> combinedParents = new Dictionary<Material, GameObject>();

    void Start()
    {
        if (autoOptimizeScene)
            OptimizeScene();
    }

    // Otimiza todos os cubos da cena
    public void OptimizeScene()
    {
        List<MeshRenderer> allRenderers = CollectOccupiedRenderers();
        if (allRenderers.Count == 0) return;

        // Cria ou limpa parents por material
        combinedParents.Clear();

        foreach (MeshRenderer mr in allRenderers)
        {
            MeshFilter mf = mr.GetComponent<MeshFilter>();
            if (mf == null || mf.sharedMesh == null) continue;
            if (!mr.gameObject.name.ToLower().Contains("cube")) continue;

            Material mat = mr.sharedMaterial;
            if (!combinedParents.ContainsKey(mat))
            {
                GameObject parent = new GameObject("Combined_" + mat.name);
                parent.transform.position = Vector3.zero;
                parent.transform.rotation = Quaternion.identity;
                combinedParents[mat] = parent;
            }

            // Cria mesh otimizada do cubo
            Mesh mesh = GenerateCubeMesh(mr, allRenderers);

            GameObject cubeObj = new GameObject(mr.gameObject.name + "_Opt");
            cubeObj.transform.position = mr.transform.position;
            cubeObj.transform.rotation = mr.transform.rotation;
            cubeObj.transform.localScale = mr.transform.localScale;
            cubeObj.transform.SetParent(combinedParents[mat].transform);

            MeshFilter newMF = cubeObj.AddComponent<MeshFilter>();
            MeshRenderer newMR = cubeObj.AddComponent<MeshRenderer>();
            newMF.mesh = mesh;
            newMR.sharedMaterial = mat;

            // Adiciona BoxCollider individual
            BoxCollider bc = cubeObj.AddComponent<BoxCollider>();
            bc.center = Vector3.zero;
            bc.size = Vector3.one;

            // Desativa cubo original
            mr.gameObject.SetActive(false);
        }

        // Opcional: você pode combinar todos os filhos do mesmo material em uma única mesh aqui para mais performance
    }

    List<MeshRenderer> CollectOccupiedRenderers()
    {
        List<MeshRenderer> renderers = new List<MeshRenderer>();
        foreach (MeshRenderer mr in FindObjectsOfType<MeshRenderer>())
        {
            MeshFilter mf = mr.GetComponent<MeshFilter>();
            if (mf != null && mf.sharedMesh != null && mf.sharedMesh.name.ToLower().Contains("cube"))
            {
                renderers.Add(mr);
            }

        }
        return renderers;
    }

    Mesh GenerateCubeMesh(MeshRenderer myRenderer, List<MeshRenderer> allRenderers)
    {
        Mesh mesh = new Mesh();
        mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;

        List<Vector3> verts = new List<Vector3>();
        List<int> tris = new List<int>();
        int triOffset = 0;

        Bounds myBounds = myRenderer.bounds;
        Vector3 h = myRenderer.transform.localScale * 0.5f;

        for (int i = 0; i < directions.Length; i++)
        {
            bool neighborFound = false;
            Vector3 dir = directions[i];

            foreach (MeshRenderer other in allRenderers)
            {
                if (other == myRenderer) continue;

                Bounds shifted = new Bounds(myBounds.center + dir * myRenderer.transform.localScale.magnitude * 0.5f, myBounds.size);
                if (other.bounds.Intersects(shifted))
                {
                    neighborFound = true;
                    break;
                }
            }

            if (!neighborFound)
            {
                AddFace(verts, tris, i, h, triOffset);
                triOffset = verts.Count;
            }
        }

        mesh.vertices = verts.ToArray();
        mesh.triangles = tris.ToArray();
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        return mesh;
    }

    void AddFace(List<Vector3> verts, List<int> tris, int dirIndex, Vector3 h, int start)
    {
        switch (dirIndex)
        {
            case 0: // frente Z+
                verts.Add(new Vector3(-h.x, -h.y, h.z));
                verts.Add(new Vector3(h.x, -h.y, h.z));
                verts.Add(new Vector3(h.x, h.y, h.z));
                verts.Add(new Vector3(-h.x, h.y, h.z));
                break;
            case 1: // trás Z-
                verts.Add(new Vector3(h.x, -h.y, -h.z));
                verts.Add(new Vector3(-h.x, -h.y, -h.z));
                verts.Add(new Vector3(-h.x, h.y, -h.z));
                verts.Add(new Vector3(h.x, h.y, -h.z));
                break;
            case 2: // cima Y+
                verts.Add(new Vector3(-h.x, h.y, h.z));
                verts.Add(new Vector3(h.x, h.y, h.z));
                verts.Add(new Vector3(h.x, h.y, -h.z));
                verts.Add(new Vector3(-h.x, h.y, -h.z));
                break;
            case 3: // baixo Y-
                verts.Add(new Vector3(-h.x, -h.y, -h.z));
                verts.Add(new Vector3(h.x, -h.y, -h.z));
                verts.Add(new Vector3(h.x, -h.y, h.z));
                verts.Add(new Vector3(-h.x, -h.y, h.z));
                break;
            case 4: // direita X+
                verts.Add(new Vector3(h.x, -h.y, h.z));
                verts.Add(new Vector3(h.x, -h.y, -h.z));
                verts.Add(new Vector3(h.x, h.y, -h.z));
                verts.Add(new Vector3(h.x, h.y, h.z));
                break;
            case 5: // esquerda X-
                verts.Add(new Vector3(-h.x, -h.y, -h.z));
                verts.Add(new Vector3(-h.x, -h.y, h.z));
                verts.Add(new Vector3(-h.x, h.y, h.z));
                verts.Add(new Vector3(-h.x, h.y, -h.z));
                break;
        }

        tris.Add(start + 0);
        tris.Add(start + 1);
        tris.Add(start + 2);
        tris.Add(start + 0);
        tris.Add(start + 2);
        tris.Add(start + 3);
    }

    // Adiciona cubo dinâmico sem refazer a cena
    public void AddDynamicCube(GameObject cube)
    {
        MeshRenderer mr = cube.GetComponent<MeshRenderer>();
        if (mr == null) return;

        List<MeshRenderer> all = CollectOccupiedRenderers();
        Material mat = mr.sharedMaterial;

        if (!combinedParents.ContainsKey(mat))
        {
            GameObject parent = new GameObject("Combined_" + mat.name);
            parent.transform.position = Vector3.zero;
            parent.transform.rotation = Quaternion.identity;
            combinedParents[mat] = parent;
        }

        Mesh mesh = GenerateCubeMesh(mr, all);

        GameObject cubeObj = new GameObject(cube.name + "_Opt");
        cubeObj.transform.position = cube.transform.position;
        cubeObj.transform.rotation = cube.transform.rotation;
        cubeObj.transform.localScale = cube.transform.localScale;
        cubeObj.transform.SetParent(combinedParents[mat].transform);

        MeshFilter mf = cubeObj.AddComponent<MeshFilter>();
        MeshRenderer newMR = cubeObj.AddComponent<MeshRenderer>();
        mf.mesh = mesh;
        newMR.sharedMaterial = mat;

        BoxCollider bc = cubeObj.AddComponent<BoxCollider>();
        bc.center = Vector3.zero;
        bc.size = Vector3.one;

        cube.SetActive(false);
    }
}
