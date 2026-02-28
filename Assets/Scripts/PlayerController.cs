using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Jump / Lift")]
    public float liftImpulse = 4.5f;     // força do “tap”
    public float maxUpSpeed = 6f;        // limita velocidade pra não virar foguete

    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // Space no PC (depois a gente adiciona toque mobile)
        if (Input.GetKeyDown(KeyCode.Space))
        {
            ApplyLift();
        }
    }

    private void ApplyLift()
    {
        // Dá um impulso pra cima
        rb.AddForce(Vector2.up * liftImpulse, ForceMode2D.Impulse);

        // Limita a velocidade máxima pra cima
        if (rb.linearVelocity.y > maxUpSpeed)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, maxUpSpeed);
        }
    }
}