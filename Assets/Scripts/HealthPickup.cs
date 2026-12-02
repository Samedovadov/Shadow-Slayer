
using UnityEngine;

public class HealthPickup : MonoBehaviour
{
    [Header("Item Data")]
    public ItemData itemData;

    [SerializeField] private ParticleSystem pickupBurstPrefab;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (itemData == null)
        {
            Debug.LogError("HealthPickup: ItemData is missing!", this);
            return;
        }

        if (itemData.itemType != ItemType.Health)
        {
            Debug.LogError("HealthPickup: Wrong ItemData type!", this);
            return;
        }

        PlayerHealth player =
            other.GetComponent<PlayerHealth>();

        if (player == null)
            return;

        int previousHealth = player.HP;
        player.Heal(itemData.amount);

        if (player.HP <= previousHealth)
            return;

        PickupBurst.Play(pickupBurstPrefab, this, new Color32(255, 105, 140, 255));
        Destroy(gameObject);
    }
}
