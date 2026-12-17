using UnityEngine;
using TMPro;

public class GameResult : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerStealing playerStealing;
    [SerializeField] private PlayerSafeZone playerSafeZone;
    [SerializeField] private GuardFSM guard;
    [SerializeField] private TMP_Text statusText;

    [Header("Settings")]
    [SerializeField] private int requiredGoods = 10;
    [SerializeField] private float captureDistance = 2.5f;

    private bool gameEnded;

    private void Start()
    {
        Time.timeScale = 1f;
    }

    private void Update()
    {
        if (gameEnded)
            return;

        statusText.text = "Stolen Goods: " +
            playerStealing.StolenGoods + "/" + requiredGoods;

        Vector3 difference = guard.transform.position -
                             playerSafeZone.transform.position;

        difference.y = 0f;

        if (guard.IsChasing &&
            !playerSafeZone.IsInSafeZone &&
            difference.magnitude <= captureDistance)
        {
            EndGame("You Lost! The guard caught you.");
        }
        else if (playerStealing.StolenGoods >= requiredGoods)
        {
            EndGame("You Won! All required goods stolen.");
        }
    }

    private void EndGame(string message)
    {
        gameEnded = true;
        statusText.text = message;
        Time.timeScale = 0f;
    }
}