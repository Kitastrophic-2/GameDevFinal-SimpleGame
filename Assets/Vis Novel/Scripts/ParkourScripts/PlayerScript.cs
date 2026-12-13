using NUnit.Framework.Constraints;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using TMPro;
using Unity.Cinemachine;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.Scripting.APIUpdating;


public class PlayerScript : MonoBehaviour
{
    public Rigidbody2D RB;
    public SpriteRenderer SR;
    public AudioSource AS;
    
    public float Speed = 5;
    public float JumpPower = 15;
    public float Gravity = 3;

    public TextMeshPro ScoreText;
    public int Score = 0;
    
    public bool grounded;
    public bool isGrounded;
    
    public bool OnGround = false;
    public bool FacingLeft = false;

    public GameObject Cage;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UpdateScore();
        RB.gravityScale = Gravity;
        Cage.SetActive(false);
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
                Die();
        }

        KeyScript key = other.gameObject.GetComponent<KeyScript>();
        if (key != null)
        {
            key.GetBumped();
            Score++;
            UpdateScore();
        }

        if (Score >= 1)
        {
            Cage.SetActive(true);
        }
        
    }
    private void OnCollisionStay2D(Collision2D other)
    {
        if(other.gameObject.tag == "Ground")
        {
            isGrounded = true;
            OnGround = true;
        }
    }
    private void OnCollisionExit2D(Collision2D other)
    {
        OnGround = false;
    }

    public void UpdateScore()
    {
        ScoreText.text = "Score: " + Score;
    }
}
