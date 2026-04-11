using UnityEngine;
using TMPro;

public class Player : MonoBehaviour
{
    public static Player instance;

    [Header("Movement")]
    public float Speed = 3f;
    public float JumpForce = 7f;

    [Header("Jump Control")]
    public bool isJumping;
    public bool canDoubleJump;

    [Header("Score")]
    public int totalScore;
    public TextMeshProUGUI scoreText;

    [Header("Win")]
    public GameObject winText;
    public int totalGems;
    private int collectedGems;

    private Rigidbody2D rig;
    private Animator anim;
    private float moveInput;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        Time.timeScale = 1f;

        rig = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

        totalScore = 0;
        collectedGems = 0;
        isJumping = false;
        canDoubleJump = false;

        UpdateScoreText();

        if (winText != null)
        {
            winText.SetActive(false);
        }

        if (rig == null)
        {
            Debug.LogError("Rigidbody2D not found on Player.");
        }

        if (anim == null)
        {
            Debug.LogError("Animator not found on Player.");
        }
    }

    void Update()
    {
        moveInput = Input.GetAxisRaw("Horizontal");

        Jump();
        UpdateAnimation();
    }

    void FixedUpdate()
    {
        Move();
    }

    void Move()
    {
        if (rig != null)
        {
            rig.linearVelocity = new Vector2(moveInput * Speed, rig.linearVelocity.y);
        }
    }

    void UpdateAnimation()
    {
        if (anim == null)
            return;

        if (moveInput > 0f)
        {
            anim.SetBool("walk", true);
            transform.eulerAngles = new Vector3(0f, 0f, 0f);
        }
        else if (moveInput < 0f)
        {
            anim.SetBool("walk", true);
            transform.eulerAngles = new Vector3(0f, 180f, 0f);
        }
        else
        {
            anim.SetBool("walk", false);
        }
    }

    void Jump()
    {
        if (rig == null || anim == null)
            return;

        if (Input.GetButtonDown("Jump"))
        {
            if (!isJumping)
            {
                rig.linearVelocity = new Vector2(rig.linearVelocity.x, 0f);
                rig.AddForce(new Vector2(0f, JumpForce), ForceMode2D.Impulse);

                isJumping = true;
                canDoubleJump = true;

                anim.SetBool("Jump", true);
                anim.SetBool("doublejump", false);

                Debug.Log("Primeiro pulo");
            }
            else if (canDoubleJump)
            {
                rig.linearVelocity = new Vector2(rig.linearVelocity.x, 0f);
                rig.AddForce(new Vector2(0f, JumpForce), ForceMode2D.Impulse);

                canDoubleJump = false;

                anim.SetBool("doublejump", true);
                anim.SetBool("Jump", false);

                Debug.Log("Double jump acionado");
            }
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            isJumping = false;
            canDoubleJump = false;

            if (anim != null)
            {
                anim.SetBool("Jump", false);
                anim.SetBool("doublejump", false);
            }
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            isJumping = true;
        }
    }

    public void UpdateScoreText()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + totalScore;
        }
    }

    public void AddScore(int amount)
    {
        totalScore += amount;
        UpdateScoreText();
    }

    public void CollectGem(int scoreValue)
    {
        totalScore += scoreValue;
        collectedGems++;

        UpdateScoreText();
        CheckWin();
    }

    public void LosePoints(int amount)
    {
        totalScore -= amount;

        if (totalScore < 0)
        {
            totalScore = 0;
        }

        UpdateScoreText();
    }

    public void TakeDamage(int amount)
    {
        LosePoints(amount);

        if (anim != null)
        {
            anim.SetTrigger("Hit");
        }
    }

    public void Bounce(float force)
    {
        if (rig == null)
            return;

        rig.linearVelocity = new Vector2(rig.linearVelocity.x, 0f);
        rig.AddForce(new Vector2(0f, force), ForceMode2D.Impulse);

        isJumping = true;

        if (anim != null)
        {
            anim.SetBool("Jump", true);
            anim.SetBool("doublejump", false);
        }
    }

    public float GetVerticalVelocity()
    {
        if (rig == null)
            return 0f;

        return rig.linearVelocity.y;
    }

    void CheckWin()
    {
        if (collectedGems >= totalGems && totalGems > 0)
        {
            if (winText != null)
            {
                winText.SetActive(true);
            }

            Time.timeScale = 0f;
        }
    }
}