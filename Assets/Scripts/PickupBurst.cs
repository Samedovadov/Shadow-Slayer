using UnityEngine;

internal static class PickupBurst
{
    public static void Play(ParticleSystem prefab, MonoBehaviour pickup, Color color)
    {
        if (prefab == null)
            return;

        SpriteRenderer sprite = pickup.GetComponentInChildren<SpriteRenderer>();
        Vector3 position = sprite != null ? sprite.bounds.center : pickup.transform.position;
        Play(prefab, position, sprite, color);
    }

    public static void Play(ParticleSystem prefab, Vector3 position, SpriteRenderer sprite, Color color)
    {
        if (prefab == null)
            return;

        ParticleSystem burst = Object.Instantiate(prefab, position, Quaternion.identity);

        if (sprite != null)
        {
            var renderer = burst.GetComponent<ParticleSystemRenderer>();
            renderer.sortingLayerID = sprite.sortingLayerID;
            renderer.sortingOrder = sprite.sortingOrder + 3;
        }

        burst.Emit(new ParticleSystem.EmitParams
        {
            velocity = Vector3.zero,
            startSize3D = Vector3.one * 0.26f,
            startLifetime = 0.14f,
            rotation = 45f,
            startColor = Color.white
        }, 1);

        const int sparkCount = 8;
        for (int i = 0; i < sparkCount; i++)
        {
            float angle = i * Mathf.PI * 2f / sparkCount;
            Vector3 velocity = new Vector3(Mathf.Cos(angle) * 1.8f, Mathf.Sin(angle) * 1.55f + 0.75f, 0f);
            float size = i % 2 == 0 ? 0.15f : 0.1f;

            burst.Emit(new ParticleSystem.EmitParams
            {
                velocity = velocity,
                startSize3D = Vector3.one * size,
                startLifetime = 0.26f + (i % 2) * 0.06f,
                rotation = 45f,
                startColor = Color.Lerp(color, Color.white, 0.2f)
            }, 1);
        }
    }
}
