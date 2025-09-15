using UnityEngine;
using System.Collections.Generic;

public class FPSCounter : MonoBehaviour
{
    [Header("Configurações")]
    [Tooltip("Atualiza a média a cada X segundos")]
    public float updateInterval = 1f;

    private float timer = 0f;
    private int frameCount = 0;

    private float fps = 0f;
    private float minFPS = float.MaxValue;
    private float maxFPS = 0f;

    private List<float> fpsSamples = new List<float>();
    private float avgFPS = 0f;

    void Update()
    {
        frameCount++;
        timer += Time.unscaledDeltaTime;

        if (timer >= updateInterval)
        {
            fps = frameCount / timer;
            frameCount = 0;
            timer = 0f;

            fpsSamples.Add(fps);
            avgFPS = 0f;
            foreach (float f in fpsSamples)
                avgFPS += f;
            avgFPS /= fpsSamples.Count;

            if (fps < minFPS) minFPS = fps;
            if (fps > maxFPS) maxFPS = fps;
        }
    }

    void OnGUI()
    {
        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = 18;
        style.normal.textColor = Color.green;

        string text = $"FPS: {fps:F1}\nMin: {minFPS:F1}\nMax: {maxFPS:F1}\nMédia: {avgFPS:F1}";
        GUI.Label(new Rect(10, 10, 200, 100), text, style);
    }
}
