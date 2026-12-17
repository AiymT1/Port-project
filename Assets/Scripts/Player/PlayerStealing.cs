using UnityEngine;

public class PlayerStealing : MonoBehaviour
{
    [SerializeField] private GoodsStorage[] locations;
    [SerializeField] private float stealRange = 2f;
    [SerializeField] private float stealInterval = 1f;

    public float StealingTimer { get; private set; }
    public int StolenGoods { get; private set; }

    private float collectionTimer;
    private GoodsStorage currentLocation;

    private void Update()
    {
        GoodsStorage location = FindNearbyLocation();

        if (!Input.GetKey(KeyCode.E) || location == null)
        {
            ResetStealing();
            return;
        }

        if (location != currentLocation)
        {
            ResetStealing();
            currentLocation = location;
        }

        StealingTimer += Time.deltaTime;
        collectionTimer += Time.deltaTime;

        if (collectionTimer >= stealInterval)
        {
            if (location.TryTakeGoods())
            {
                StolenGoods++;
                Debug.Log("Stolen goods: " + StolenGoods);
            }

            collectionTimer = 0f;
        }
    }

    private GoodsStorage FindNearbyLocation()
    {
        foreach (GoodsStorage location in locations)
        {
            float distance = Vector3.Distance(
                transform.position,
                location.InteractionPoint.position
            );

            if (distance <= stealRange && location.Goods > 0)
                return location;
        }

        return null;
    }

    private void ResetStealing()
    {
        StealingTimer = 0f;
        collectionTimer = 0f;
        currentLocation = null;
    }
}