using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Movement : MonoBehaviour
{
    public Rigidbody2D myRB;
    public SpriteRenderer myRenderer;
    public Animator myAnimator;
    public float maxSpeed; // movement speed
    bool facingRight = true;
    bool grounded = false; // for jumping
    float groundCheckRadius = 0.2f; // radius of circle at bottom of our player to check for ground
    public LayerMask groundLayer;
    public Transform groundCheck; // location we are checking the ground at
    public float jumpPower; // amount of player to apply to character so he can jump
    public GameObject loseScreen; //so player cannot move when game is over
    // Update is called once per frame
    void Update()
    {
        if (loseScreen.activeSelf != true) //so player cannot move when game is over
        {
            // jumping
            if (grounded && Input.GetAxisRaw("Jump") > 0)
            {
                myAnimator.SetBool("isGrounded", false);
                myRB.velocity = new Vector2(myRB.velocity.x, 0f);  // stop moving up so we jump the same distance every time
                myRB.AddForce(new Vector2(0f, jumpPower), ForceMode2D.Impulse);  // apply jump force to move player up, applied all at once
                grounded = false;
            }

            // is little circle at player feet, hitting a grounded layer
            grounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer); // creates the little circle at the Players feet and sees if it is touching a grounded layer
            myAnimator.SetBool("isGrounded", grounded);

            // movement left and right
            float move = Input.GetAxisRaw("Horizontal");

            if (move > 0 && !facingRight)
            {
                facingRight = !facingRight;
                myRenderer.flipX = !myRenderer.flipX;
            }
            else if (move < 0 && facingRight)
            {
                facingRight = !facingRight;
                myRenderer.flipX = !myRenderer.flipX;
            }
            myRB.velocity = new Vector2(move * maxSpeed, myRB.velocity.y);
            myAnimator.SetFloat("MoveSpeed", Mathf.Abs(move));
        }
    }
        
}