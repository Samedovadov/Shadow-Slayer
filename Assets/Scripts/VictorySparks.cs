using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(TextMeshProUGUI))]
public sealed class VictorySparks : MonoBehaviour
{
    private IEnumerator Start()
    {
        yield return null;

        var title = GetComponent<TextMeshProUGUI>();
        title.ForceMeshUpdate();
        Bounds text = title.textBounds;
        var parent = (RectTransform)title.rectTransform.parent;
        float halfWidth = parent.rect.width * 0.5f;

        for (int side = -1; side <= 1; side += 2)
        {
            float edge = Mathf.Min(text.extents.x + 16f, halfWidth * 0.65f);
            float space = Mathf.Min(190f, halfWidth - edge - 22f);
            Vector2 origin = new Vector2(side * edge, text.center.y + text.extents.y * 0.45f);

            for (int i = 0; i < 16; i++)
            {
                Vector2 travel = new Vector2(side * Random.Range(0.25f, 1f) * space, Random.Range(35f, 145f));
                StartCoroutine(AnimateSpark(title.rectTransform, origin, travel, i));
            }
        }
    }

    private IEnumerator AnimateSpark(RectTransform title, Vector2 origin, Vector2 travel, int index)
    {
        var spark = new GameObject("Victory Spark", typeof(RectTransform), typeof(Image));
        spark.layer = gameObject.layer;
        var rect = (RectTransform)spark.transform;
        rect.SetParent(title, false);
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = origin;
        rect.localRotation = Quaternion.Euler(0f, 0f, 45f);

        var image = spark.GetComponent<Image>();
        image.raycastTarget = false;
        Color color = index % 4 == 0 ? Color.white : new Color32(255, 200, 90, 255);
        float size = Random.Range(13f, 29f);
        float lifetime = Random.Range(0.8f, 1.25f);

        for (float elapsed = 0f; elapsed < lifetime; elapsed += Time.unscaledDeltaTime)
        {
            float progress = elapsed / lifetime;
            float spread = 1f - (1f - progress) * (1f - progress);
            rect.anchoredPosition = origin + travel * spread + Vector2.down * (40f * progress * progress);
            rect.sizeDelta = Vector2.one * (size * (1f - progress * 0.65f));
            color.a = 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.25f, 1f, progress));
            image.color = color;
            yield return null;
        }

        Destroy(spark);
    }
}
