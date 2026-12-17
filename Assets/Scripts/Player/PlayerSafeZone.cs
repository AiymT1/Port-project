using UnityEngine;

public class PlayerSafeZone : MonoBehaviour
{
    public bool IsInSafeZone { get; private set; }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("SafeZone"))
        {
            IsInSafeZone = true;
            Debug.Log("Player is safe");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("SafeZone"))
        {
            IsInSafeZone = false;
            Debug.Log("Player is no longer safe");
        }
    }
}