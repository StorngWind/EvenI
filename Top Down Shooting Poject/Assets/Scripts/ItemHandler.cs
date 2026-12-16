using UnityEngine;

public class ItemHandler : MonoBehaviour
{
    [SerializeField] private ItemData itemData;
    private bool collected;

    public bool TryCollect(PlayerController player)
    {
        if (collected || itemData == null) return false;
        collected = true;
        player.UseItem(itemData);
        gameObject.SetActive(false);
        Destroy(gameObject);
        return true;
    }
}
