using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Rendering;

public class Player : MonoBehaviour
{
    [Header("Components")]
    public Rigidbody2D myRigidbody;
    public Animator animator;

    [Header("Movement Settings")]
    public Vector2 friction = new Vector2(.1f, 0);
    public float speed;
    public float sprint;

    [Header("Jump Settings")]
    public float forceJump = 2f;

    [Header("Animation Settings")]
    public string boolRun = "Run";

    private float _currentSpeed;

    private void Update()
    {
        Moviment();
        Jump();
    }

    private void Moviment()
    {
        if (Input.GetKey(KeyCode.LeftShift))
            _currentSpeed = sprint;
        else
            _currentSpeed = speed;


        if (Input.GetKey(KeyCode.LeftArrow))
        {
            myRigidbody.linearVelocity = new Vector2(-_currentSpeed, myRigidbody.linearVelocity.y);
            animator.SetBool(boolRun, true);
            transform.localScale = new Vector3(-1, 1, 1); 
        }
        else if (Input.GetKey(KeyCode.RightArrow))
        {
            myRigidbody.linearVelocity = new Vector2(_currentSpeed, myRigidbody.linearVelocity.y);
            animator.SetBool(boolRun, true);
            transform.localScale = new Vector3(1, 1, 1); 
        }
        else
        {
            animator.SetBool(boolRun, false);
        }

        if (myRigidbody.linearVelocity.x > 0)
        {
            myRigidbody.linearVelocity -= friction;
        }
        else if (myRigidbody.linearVelocity.x < 0)
        {
            myRigidbody.linearVelocity += friction;
        }
    }


    private void Jump()
    {
        if (Input.GetKeyDown(KeyCode.Space))
            myRigidbody.linearVelocity = Vector2.up * forceJump;
    }
}
