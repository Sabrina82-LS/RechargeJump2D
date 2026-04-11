using UnityEngine;

public class Star : MonoBehaviour
{
    public int scoreValue = 50; // pontos que a estrela dá

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (Player.instance != null)
            {
                Player.instance.AddScore(scoreValue);
            }

            Destroy(gameObject);
        }
    }
}