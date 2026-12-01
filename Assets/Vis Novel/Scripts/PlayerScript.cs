using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.Scripting.APIUpdating;


public class PlayerScript : MonoBehaviour
{
    public Rigidbody2D RB;
    public TextMeshPro HealthText;
    public SpriteRenderer SR;
    public AudioSource AS;
    
    public float Speed = 5;
    public float JumpPower = 15;
    public float Gravity = 3;
    
    public int Score = 0;
    public int Health = 1;
    
    public bool grounded;
    public bool isGrounded;
    
    public bool OnGround = false;
    public bool FacingLeft = false;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UpdateHealth();
        RB.gravityScale = Gravity;
    }

    void Update()
    {
        Vector2 vel = RB.linearVelocity;
        if (Keyboard.current.dKey.isPressed)
        {
            vel.x = Speed;
            FacingLeft = false;
        }
        else if (Keyboard.current.aKey.isPressed)
        {
            vel.x = -Speed;
            FacingLeft = true;
        }
        else
        {
            vel.x = 0;
        }
        if (Keyboard.current.spaceKey.wasPressedThisFrame && CanJump())
        {
            vel.y = JumpPower;
        }
        RB.linearVelocity = vel;
        SR.flipX = FacingLeft;
    }


    public void UpdateHealth()
    {
        HealthText.text = "Health:" + Health;
    }
    public void Die()
    {
        SceneManager.LoadScene("BadEnding");
    }


    public bool CanJump()
    {
        return OnGround;
    }
    private void OnCollisionEnter2D(Collision2D other)
    {
        OnGround = true;
        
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
        if (key != null && gameObject.tag == "Barrier")
        {
            key.GetBumped();
            Score++;
            Destroy(gameObject);
        }
        
    }
    void OnCollisionStay2D(Collision2D collision)
    {
        if(collision.gameObject.tag == "Ground")
        {
            isGrounded = true;
        }
    }
    private void OnCollisionExit2D(Collision2D other)
    {
        OnGround = false;
    }
}
