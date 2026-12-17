using UnityEngine;

public class WorkerFSM : MonoBehaviour
{
    private enum WorkerRole
    {
        Farmer,
        Merchant
    }

    private enum WorkerState
    {
        MoveToCollection,
        Collect,
        Transport,
        Deposit
    }

    [Header("References")]
    [SerializeField] private PathFollower movement;
    [SerializeField] private GoodsStorage collectionLocation;
    [SerializeField] private GoodsStorage deliveryLocation;
    [SerializeField] private PlayerSafeZone player;
    [SerializeField] private GameObject cargoVisual;

    [Header("Settings")]
    [SerializeField] private WorkerRole role;
    [SerializeField] private float collectionTime = 2f;
    [SerializeField] private float depositTime = 1f;
    [SerializeField] private float detectionRange = 5f;
    [SerializeField] private int shipmentCapacity = 3;

    [Header("Current Status")]
    [SerializeField] private WorkerState state;
    [SerializeField] private int carriedGoods;

    public bool ThiefDetected { get; private set; }

    private float stateTimer;

    private void Start()
    {
        ChangeState(WorkerState.MoveToCollection);
    }

    private void Update()
    {
        CheckForThief();

        switch (state)
        {
            case WorkerState.MoveToCollection:

                if (movement.HasArrived &&
                    collectionLocation.Goods > 0)
                {
                    ChangeState(WorkerState.Collect);
                }

                break;

            case WorkerState.Collect:

                stateTimer += Time.deltaTime;

                if (stateTimer >= collectionTime)
                {
                    CollectGoods();

                    if (carriedGoods > 0)
                        ChangeState(WorkerState.Transport);
                }

                break;

            case WorkerState.Transport:

                if (movement.HasArrived)
                    ChangeState(WorkerState.Deposit);

                break;

            case WorkerState.Deposit:

                stateTimer += Time.deltaTime;

                if (stateTimer >= depositTime)
                {
                    DepositGoods();
                    ChangeState(WorkerState.MoveToCollection);
                }

                break;
        }
    }

    private void ChangeState(WorkerState newState)
    {
        state = newState;
        stateTimer = 0f;

        switch (state)
        {
            case WorkerState.MoveToCollection:

                movement.SetDestination(
                    collectionLocation.InteractionPoint
                );

                break;

            case WorkerState.Transport:

                movement.SetDestination(
                    deliveryLocation.InteractionPoint
                );

                break;

            case WorkerState.Collect:
            case WorkerState.Deposit:

                movement.Stop();

                break;
        }
    }

    private void CollectGoods()
    {
        if (role == WorkerRole.Farmer)
        {
            if (collectionLocation.TryTakeGoods())
                carriedGoods++;
        }
        else
        {
            while (carriedGoods < shipmentCapacity &&
                   collectionLocation.TryTakeGoods())
            {
                carriedGoods++;
            }
        }

        cargoVisual.SetActive(carriedGoods > 0);
    }

    private void DepositGoods()
    {
        while (carriedGoods > 0)
        {
            deliveryLocation.AddGoods();
            carriedGoods--;
        }

        cargoVisual.SetActive(false);
    }

    private void CheckForThief()
    {
        float distance = Vector3.Distance(
            transform.position,
            player.transform.position
        );

        ThiefDetected = distance <= detectionRange &&
                        !player.IsInSafeZone;
    }
}