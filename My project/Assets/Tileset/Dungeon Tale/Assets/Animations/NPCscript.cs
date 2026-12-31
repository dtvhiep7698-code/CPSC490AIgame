// NPCscript.cs
using UnityEngine;
using UnityEngine.InputSystem;

public class NPCscript : MonoBehaviour
{
    [Header("Interaction Range")]
    public float interactRange = 10f;

    [HideInInspector] public bool playerInRange = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) playerInRange = true;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player")) playerInRange = false;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactRange);
    }
}