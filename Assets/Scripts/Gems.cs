using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gems : MonoBehaviour
{
    private CircleCollider2D circle;
    private AudioSource audioSource;

    public int Score;

    void Start()
    {
        circle = GetComponent<CircleCollider2D>();
        audioSource = GetComponent<AudioSource>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            circle.enabled = false;

            if (Player.instance != null)
            {
                Player.instance.CollectGem(Score);
            }

            if (audioSource != null)
            {
                audioSource.Play();
                Destroy(gameObject, 1f);
            }
            else
            {
                Destroy(gameObject);
            }
        }
    }
}