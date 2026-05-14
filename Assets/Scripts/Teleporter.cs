using System.Collections;
using UnityEngine;

public class Teleporter : MonoBehaviour
{
    [Header("Teleporter Sides")]
    [SerializeField] private Collider2D sideA;
    [SerializeField] private Collider2D sideB;

    [Header("Settings")]
    [SerializeField] private string playerTag = "Player";
    [SerializeField] private float teleportCooldown = 0.5f;

    private bool isCooldown = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // 1. Check if the object is the player and if the teleporter is ready
        if (isCooldown || !collision.CompareTag(playerTag)) return;

        // 2. Determine which side was triggered and find the destination
        Transform destination = null;

        if (collision.IsTouching(sideA))
        {
            destination = sideB.transform;
        }
        else if (collision.IsTouching(sideB))
        {
            destination = sideA.transform;
        }

        // 3. Teleport the player if a valid destination was found
        if (destination != null)
        {
            StartCoroutine(TeleportSequence(collision.transform, destination.position));
        }
    }

    private IEnumerator TeleportSequence(Transform playerTransform, Vector3 destinationPos)
    {
        isCooldown = true;

        // Move the player to the destination coordinates
        playerTransform.position = destinationPos;

        // Wait for the cooldown duration before allowing another teleport
        yield return new WaitForSeconds(teleportCooldown);
        
        isCooldown = false;
    }
}