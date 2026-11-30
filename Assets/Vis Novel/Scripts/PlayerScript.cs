using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.Scripting.APIUpdating;


public class PlayerScript : MonoBehaviour
{
    public Rigidbody2D RB;
    public TextMeshPro HealthText;
    public float Speed = 5;
    public int Score = 0;
    public int Health = 3;
    public bool grounded;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UpdateHealth();
    }

    void Update()
    {
    }

    private Vector2 Move(float currentSpeed)
    {
        Vector2 vel = new Vector2(0, 0);
       
        if(Keyboard.current.aKey.isPressed)
        {
            vel.x = -currentSpeed;
        }
        if(Keyboard.current.dKey.isPressed)
        {
            vel.x = currentSpeed;
        }
        return vel;
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Flame"))
        {
            Health--;
            UpdateHealth();
            if (Health <= 0)
            {
                Die();
            }
        }

        KeyScript key = other.gameObject.GetComponent<KeyScript>();
        if (key != null)
        {
            key.GetBumped();
            Score++;
        }
    }
    public void UpdateHealth()
    {
        HealthText.text = "Health:" + Health;
    }
    public void Die()
    {
        SceneManager.LoadScene("BadEnding");
    }
}
