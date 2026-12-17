using UnityEngine;

public class GuardFSM : MonoBehaviour
{
    private enum GuardState
    {
        Roam,
        Chase,
        Wait,
        Return
    }

    [Header("References")]
    [SerializeField] private PathFollower movement;
    [SerializeField] private PlayerSafeZone player;
    [SerializeField] private PlayerStealing playerStealing;
    [SerializeField] private WorkerFSM farmer;
    [SerializeField] private WorkerFSM merchant;

    [Header("Settings")]
    [SerializeField] private Transform[] roamPoints;
    [SerializeField] private float stealingThreshold = 3f;
    [SerializeField] private float waitTime = 4f;

    [Header("Current Status")]
    [SerializeField] private GuardState state;

    public bool IsChasing => state == GuardState.Chase;

    private int roamIndex;
    private float waitTimer;

    private void Start()
    {
        ChangeState(GuardState.Roam);
    }

    private void Update()
    {
        switch (state)
        {
            case GuardState.Roam:

                if (ShouldChase())
                    ChangeState(GuardState.Chase);
                else if (movement.HasArrived)
                    ChooseRoamPoint();

                break;

            case GuardState.Chase:

                if (player.IsInSafeZone)
                    ChangeState(GuardState.Wait);

                break;

            case GuardState.Wait:

                waitTimer += Time.deltaTime;

                if (waitTimer >= waitTime)
                    ChangeState(GuardState.Return);

                break;

            case GuardState.Return:

                if (movement.HasArrived)
                    ChangeState(GuardState.Roam);

                break;
        }
    }

    private bool ShouldChase()
    {
        bool alertReceived =
            farmer.ThiefDetected || merchant.ThiefDetected;

        bool excessiveStealing =
            playerStealing.StealingTimer >= stealingThreshold;

        return !player.IsInSafeZone &&
               (alertReceived || excessiveStealing);
    }

    private void ChangeState(GuardState newState)
    {
        state = newState;

        switch (state)
        {
            case GuardState.Roam:

                ChooseRoamPoint();
                break;

            case GuardState.Chase:

                movement.SetDestination(player.transform);
                break;

            case GuardState.Wait:

                movement.Stop();
                waitTimer = 0f;
                break;

            case GuardState.Return:

                movement.SetDestination(roamPoints[roamIndex]);
                break;
        }

        Debug.Log("Guard state: " + state);
    }

    private void ChooseRoamPoint()
    {
        roamIndex = (roamIndex + Random.Range(
            1, roamPoints.Length
        )) % roamPoints.Length;

        movement.SetDestination(roamPoints[roamIndex]);
    }
}