using UnityEngine;

public class SliceTrap : MonoBehaviour
{
    public int damagePoints = 10;
    private bool canDamage = true;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && canDamage)
        {
            Player player = collision.GetComponent<Player>();

            if (player != null)
            {
                player.TakeDamage(damagePoints);
                canDamage = false;
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            canDamage = true;
        }
    }
}