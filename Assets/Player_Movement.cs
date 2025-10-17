using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;


public class Player_Movement : MonoBehaviour
{

    public float speed;
    public Vector2 move;
    public Vector3 movement;

    Rigidbody rb;
    public bool isGrounded;
    public float jumpStrength = 7f;

    public Animator animator;

    public String currentAnimation = "";

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        MovePlayer();
        CheckAnimation();
    }

    public void MovePlayer()
    {
        movement = new Vector3(move.x, 0f, move.y);
        transform.Translate(movement * speed * Time.deltaTime, Space.World);
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(movement), 0.3f);
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        move = context.ReadValue<Vector2>();
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Debug.Log("Jump button pressed");

            if (isGrounded)
            {
                rb.AddForce(Vector3.up * jumpStrength, ForceMode.Impulse);
                ChangeAnimation("jumping");
            }
        }
    }


    void OnCollisionEnter(Collision collision)
    {
        Debug.Log("Collided with " + collision.gameObject.name);

        if (collision.gameObject.CompareTag("Ground"))
        {
            Debug.Log("Player landed on the ground!");
            isGrounded = true;

            if (movement.x != 0 || movement.z != 0)
            {
                ChangeAnimation("walk_cycle");
            }
            else
            {
                ChangeAnimation("idle");
            }
        }

        else if (collision.gameObject.CompareTag("Obstacle"))
        {
            Debug.Log("Player has died!");
            SceneManager.LoadScene("Level 1");
        }
    }


    void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            Debug.Log("Player left the ground!");
            isGrounded = false;

        }
    }

    public void ChangeAnimation(String animation, float crossfade = 0.4f)
    {
        if (currentAnimation != animation)
        {
            currentAnimation = animation;
            animator.CrossFade(animation, crossfade);
        }
    }

    public void CheckAnimation()
    {
        if (currentAnimation == "jumping")
        {
            return;
        }

        if (movement.x != 0 || movement.z != 0)
        {
            ChangeAnimation("walk_cycle");
        }
        else
        {
            ChangeAnimation("idle");
        }
    }

}
