using UnityEngine;
using System.Collections.Generic;

[DisallowMultipleComponent]
public class UniversalSceneOptimizerStaticOnly : MonoBehaviour
{
    [Header("Configurações Gerais")]
    [Tooltip("Atualiza o culling a cada X segundos")]
    public float updateInterval = 0.2f;

    [Tooltip("Tamanho mínimo do objeto para ser considerado no culling")]
    public float minObjectSize = 0.1f;

    private Camera mainCam;
    private float timer = 0f;
    private Renderer[] allRenderers;
    private ParticleSystem[] allParticles;

    void Start()
    {
        mainCam = Camera.main;
        if (mainCam == null)
        {
            Debug.LogWarning("UniversalSceneOptimizer: Nenhuma câmera principal encontrada.");
            return;
        }

        // Captura todos os renderers da cena
        allRenderers = FindObjectsOfType<Renderer>();

        // Captura todos os sistemas de partículas
        allParticles = FindObjectsOfType<ParticleSystem>();

        // Aplica Static Batching apenas em objetos estáticos
        List<GameObject> staticObjects = new List<GameObject>();
        foreach (Renderer rend in allRenderers)
        {
            if (rend.gameObject.isStatic)
            {
                staticObjects.Add(rend.gameObject);
            }
        }
        if (staticObjects.Count > 0)
        {
            StaticBatchingUtility.Combine(staticObjects.ToArray(), gameObject);
        }
    }

    void Update()
    {
        if (mainCam == null) return;

        timer += Time.deltaTime;
        if (timer >= updateInterval)
        {
            ApplyOptimization();
            timer = 0f;
        }
    }

    void ApplyOptimization()
    {
        Plane[] camFrustum = GeometryUtility.CalculateFrustumPlanes(mainCam);

        // Otimização de renderers
        foreach (Renderer rend in allRenderers)
        {
            if (rend == null) continue;

            float size = rend.bounds.size.magnitude;
            bool inView = GeometryUtility.TestPlanesAABB(camFrustum, rend.bounds);
            bool isVisible = inView && size >= minObjectSize;

            rend.enabled = isVisible;
        }

        // Otimização de partículas
        foreach (ParticleSystem ps in allParticles)
        {
            if (ps == null) continue;

            var rend = ps.GetComponent<Renderer>();
            if (rend == null) continue;

            bool inView = GeometryUtility.TestPlanesAABB(camFrustum, rend.bounds);
            var emission = ps.emission;
            emission.enabled = inView;
        }
    }
}
