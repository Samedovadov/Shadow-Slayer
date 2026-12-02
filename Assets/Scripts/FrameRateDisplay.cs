using UnityEngine;

public sealed class FrameRateDisplay : MonoBehaviour
{
#if UNITY_EDITOR || DEVELOPMENT_BUILD
    private const float SampleInterval = 0.5f;

    private int frameCount;
    private double sampleStart;
    private string label = "FPS: ...";
    private GUIStyle labelStyle;

    private void OnEnable()
    {
        sampleStart = Time.realtimeSinceStartupAsDouble;
        frameCount = 0;
        label = "FPS: ...";
    }

    private void Update()
    {
        frameCount++;
        double now = Time.realtimeSinceStartupAsDouble;
        double elapsed = now - sampleStart;
        if (elapsed < SampleInterval)
            return;

        label = $"FPS: {Mathf.RoundToInt((float)(frameCount / elapsed))}";
        sampleStart = now;
        frameCount = 0;
    }

    private void OnGUI()
    {
        if (labelStyle == null)
        {
            labelStyle = new GUIStyle(GUI.skin.box)
            {
                alignment = TextAnchor.MiddleCenter,
                fontStyle = FontStyle.Bold
            };
            labelStyle.normal.textColor = Color.white;
        }

        Rect safe = Screen.safeArea;
        int size = Mathf.Clamp(Mathf.RoundToInt(Screen.height * 0.041f), 14, 64);
        labelStyle.fontSize = size;
        float width = size * 5.4f;
        float margin = size * 0.45f;
        var rect = new Rect(safe.center.x - width * 0.5f,
            Screen.height - safe.yMax + margin, width, size * 1.6f);
        GUI.Box(rect, label, labelStyle);
    }
#endif
}
