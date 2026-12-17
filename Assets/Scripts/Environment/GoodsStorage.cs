using UnityEngine;

public class GoodsStorage : MonoBehaviour
{
    [SerializeField] private int goods;
    [SerializeField] private Transform interactionPoint;

    public int Goods => goods;
    public Transform InteractionPoint => interactionPoint;

    public bool TryTakeGoods()
    {
        if (goods <= 0)
            return false;

        goods--;
        return true;
    }

    public void AddGoods()
    {
        goods++;
    }
}