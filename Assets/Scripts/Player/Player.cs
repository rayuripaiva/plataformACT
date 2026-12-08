using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Rendering;

public class Player : MonoBehaviour
{

    

    [Header("Components")]
    public Rigidbody2D myRigidbody;
    public Animator animator;
    public HealthBase healthBase;

    [Header("Setup")]

    public SOPlayerSetup soPlayerSetup;
   

    private float _currentSpeed;
    

    private void Awake()
    {
        if (healthBase != null)
        {
            healthBase.OnKill += OnPlayerKill;
        }
    }

    private void OnPlayerKill()
    {
        healthBase.OnKill -= OnPlayerKill;

        animator.SetTrigger(soPlayerSetup.triggerDeath);
    }

    private void Update()
    {
        Moviment();
        Jump();
    }

    private void Moviment()
    {
        if (Input.GetKey(KeyCode.LeftShift))
            _currentSpeed = soPlayerSetup.sprint;
        else
            _currentSpeed = soPlayerSetup.speed;


        if (Input.GetKey(KeyCode.LeftArrow))
        {
            myRigidbody.linearVelocity = new Vector2(-_currentSpeed, myRigidbody.linearVelocity.y);
            animator.SetBool(soPlayerSetup.boolRun, true);
            transform.localScale = new Vector3(-1, 1, 1); 
        }
        else if (Input.GetKey(KeyCode.RightArrow))
        {
            myRigidbody.linearVelocity = new Vector2(_currentSpeed, myRigidbody.linearVelocity.y);
            animator.SetBool(soPlayerSetup.boolRun, true);
            transform.localScale = new Vector3(1, 1, 1); 
        }
        else
        {
            animator.SetBool(soPlayerSetup.boolRun, false);
        }

        if (myRigidbody.linearVelocity.x > 0)
        {
            myRigidbody.linearVelocity -= soPlayerSetup.friction;
        }
        else if (myRigidbody.linearVelocity.x < 0)
        {
            myRigidbody.linearVelocity += soPlayerSetup.friction;
        }
    }


    private void Jump()
    {
        if (Input.GetKeyDown(KeyCode.Space))
            myRigidbody.linearVelocity = Vector2.up * soPlayerSetup.forceJump;
    }
}
