using UnityEngine;

public class ItemComponent : MonoBehaviour
{
    public enum ItemType { Dynamite, HealthPill, DrillPill, SpeedPill }

    [SerializeField] ItemType _itemType;

    public ItemType Consume()
    {
        Destroy(gameObject);

        return _itemType;
    }
}
