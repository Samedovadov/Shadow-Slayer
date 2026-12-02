using UnityEngine;

public sealed class EnemySpirit : MonoBehaviour
{
    private const float Duration = 0.55f;
    private static readonly Color SpiritColor = new Color(0.64f, 0.87f, 1f, 0.82f);

    private SpriteRenderer spiritRenderer;
    private Vector3 startPosition;
    private float elapsed;

    public static void Spawn(SpriteRenderer source)
    {
        if (source.sprite == null)
            return;

        var ghost = new GameObject("Enemy Spirit");
        ghost.transform.SetPositionAndRotation(source.transform.position, source.transform.rotation);
        ghost.transform.localScale = source.transform.lossyScale;

        var renderer = ghost.AddComponent<SpriteRenderer>();
        renderer.sprite = source.sprite;
        renderer.flipX = source.flipX;
        renderer.flipY = source.flipY;
        renderer.sortingLayerID = source.sortingLayerID;
        renderer.sortingOrder = source.sortingOrder + 2;
        renderer.color = SpiritColor;

        var spirit = ghost.AddComponent<EnemySpirit>();
        spirit.spiritRenderer = renderer;
        spirit.startPosition = ghost.transform.position;
    }

    private void Update()
    {
        elapsed += Time.deltaTime;
        float progress = Mathf.Clamp01(elapsed / Duration);
        float drift = Mathf.Sin(progress * Mathf.PI) * 0.18f;
        transform.position = startPosition + new Vector3(drift, progress * 1.1f, 0f);

        Color color = SpiritColor;
        color.a *= 1f - progress;
        spiritRenderer.color = color;

        if (progress >= 1f)
            Destroy(gameObject);
    }
}
