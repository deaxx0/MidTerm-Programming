using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerScript : MonoBehaviour
{
    //These are the player's Variables, the raw info that defines them

    //The Rigidbody2D is a component that gives the player physics, and is what we use to move
    public Rigidbody2D rb;

    //TextMeshPro is a component that draws text on the screen.
    //We use this one to show our score.
    public TextMeshPro ScoreText;

    //tracking health
    public TextMeshPro HealthText;

    

    //This will control how fast the player moves
    public float Speed = 5;

    //This is how many points we currently have
    public int Score = 0;

    //health
    public int Health = 2;

    //This allows the player to jump
    public float jumpForce = 5f;
    public bool isGrounded;

   

    

    //Start automatically gets triggered once when the objects turns on/the game starts
    void Start()
    {
        //assigning variable and calling Rigidbody2D
        rb = GetComponent<Rigidbody2D>();
        
        //During setup we call UpdateScore to make sure our score text looks correct
        UpdateScore();
        UpdateHealth();

        
    }
    //when a player is on an object, they're grounded, when they're not, they're not grounded
    void OnCollisionStay2D()
    {
        isGrounded = true;
    }
    void OnCollisionExit2D()
    {
        isGrounded = false;
    }
    //Update is a lot like Start, but it automatically gets triggered once per frame
    //Most of an object's code will be called from Update--it controls things that happen in real time
    void Update()
    {
       
        //The code below controls the character's movement
        //First we make a variable that we'll use to record how we want to move
        Vector2 vel = new Vector2(0, 0);

        //Then we use if statement to figure out what that variable should look like

        //If I hold the right arrow key, the player should move right. . .
        if (Keyboard.current.rightArrowKey.isPressed)
        {
            vel.x = Speed;
        }
        //If I hold the left arrow, the player should move left. . .
        if (Keyboard.current.leftArrowKey.isPressed)
        {
            vel.x = -Speed;
        }
        //If I press the up arrow, the player should jump, it checks each frame to make sure player is grounded
        if (Keyboard.current.upArrowKey.wasPressedThisFrame && isGrounded)
        {
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            isGrounded = false;
        }
        //If I hold the down arrow, the player should move down. . .
        if (Keyboard.current.downArrowKey.isPressed)
        {
            vel.y = -Speed;
        }
        //press space to restart
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            SceneManager.LoadScene("Example 3");
        }

        //Finally, I take that variable and I feed it to the component in charge of movement, only change x so y doesn't effect jump
        rb.linearVelocity = new Vector2(vel.x, rb.linearVelocity.y);
    }

    //This gets called whenever you bump into another object, like a wall or coin.
    public void OnCollisionEnter2D(Collision2D other)
    {
        //This checks to see if the thing you bumped into had the Hazard tag
        //If it does...
        if (other.gameObject.CompareTag("Hazard"))
        
            //Run your 'you lose' function!
            UpdateHealth(-1);
        if (Health <= 0)
        {
            Die();
        }
        

        //This checks to see if the thing you bumped into has the CoinScript script on it
        CoinScript coin = other.gameObject.GetComponent<CoinScript>();
        //If it does, run the code block belows
        if (coin != null)
        {
            //Tell the coin that you bumped into them so they can self destruct or whatever
            coin.GetBumped();
            //Make your score variable go up by one. . .
            Score++;
            //And then update the game's score text
            UpdateScore();
        }
    }

    //This function updates the game's score text to show how many points you have
    //Even if your 'score' variable goes up, if you don't update the text the player doesn't know
   
    
    
    
    
    public void UpdateScore()
    {
        ScoreText.text = "Coins: " + Score;
        //This function displays victory screen and stops stopwatch when player collects 5 coins 
        if (Score == 5)
        {
           
            SceneManager.LoadScene("You Win");

        }
    }


    //Update health on screen
    public void UpdateHealth(int deltaHealth)
    {
        Health += deltaHealth;
        HealthText.text = "Health: " + Health;
    }

    public void UpdateHealth()
    {
        HealthText.text = "Health: " + Health;
    }

    //If this function is called, the player character dies. The game goes to a 'Game Over' screen.
    public void Die()
    {
        SceneManager.LoadScene("Game Over");

    }







}
