using UnityEngine;
using System.Collections;

public class Enemy : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 3f;
    public Transform pointA;
    public Transform pointB;

    [Header("Enemy Health")]
    public int maxHealth = 30;
    public int stompDamage = 10;

    [Header("Bounce")]
    public float bounceForce = 8f;

    [Header("Animation")]
    public string hitTriggerName = "HitEnemei";

    [Header("Hit Control")]
    public float hitCooldown = 0.3f;

    private Transform target;
    private Animator anim;
    private int currentHealth;
    private bool canBeHit = true;
    private bool isDead = false;

    void Start()
    {
        target = pointB;
        anim = GetComponent<Animator>();
        currentHealth = maxHealth;
        FaceRight();
    }

    void Update()
    {
        if (isDead)
            return;

        if (pointA == null || pointB == null)
            return;

        // Move between patrol points
        transform.position = Vector2.MoveTowards(
            transform.position,
            target.position,
            speed * Time.deltaTime
        );

        // Change direction when reaching a point
        if (Vector2.Distance(transform.position, target.position) <= 0.05f)
        {
            if (target == pointB)
            {
                target = pointA;
                FaceLeft();
            }
            else
            {
                target = pointB;
                FaceRight();
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isDead || !canBeHit)
            return;

        if (!collision.CompareTag("Player"))
            return;

        Player player = collision.GetComponent<Player>();

        if (player == null)
            return;

        // Check if player is above the enemy and falling
        bool playerIsAbove = player.transform.position.y > transform.position.y + 0.2f;
        bool playerIsFalling = player.GetVerticalVelocity() <= 0f;

        if (playerIsAbove && playerIsFalling)
        {
            TakeStompDamage();

            // Make player bounce after stomping enemy
            player.Bounce(bounceForce);
        }
    }

    void TakeStompDamage()
    {
        canBeHit = false;
        currentHealth -= stompDamage;

        if (anim != null && !string.IsNullOrEmpty(hitTriggerName))
        {
            anim.SetTrigger(hitTriggerName);
        }

        Debug.Log("Enemy HP: " + currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            StartCoroutine(HitCooldownRoutine());
        }
    }

    void Die()
    {
        isDead = true;
        Destroy(gameObject, 0.15f);
    }

    void FaceRight()
    {
        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x);
        transform.localScale = scale;
    }

    void FaceLeft()
    {
        Vector3 scale = transform.localScale;
        scale.x = -Mathf.Abs(scale.x);
        transform.localScale = scale;
    }

    IEnumerator HitCooldownRoutine()
    {
        yield return new WaitForSeconds(hitCooldown);
        canBeHit = true;
    }
}