using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Unity.VisualScripting;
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

    [Header("Jump Collision Check")]
    public Collider2D collider2D;
    public float distToGround;
    public float spaceToGround = .1f;
    public ParticleSystem jumpVFX;

    

    private void Awake()
    {
        if (healthBase != null)
        {
            healthBase.OnKill += OnPlayerKill;
        }

        if (collider2D != null)
        { 
            distToGround = collider2D.bounds.extents.y;
        }
    }

    private bool IsGrounded()
    {
        Debug.DrawRay(transform.position, -Vector2.up, Color.magenta, distToGround + spaceToGround);
        return Physics2D.Raycast(transform.position, -Vector2.up, distToGround + spaceToGround);
    }

    private void OnPlayerKill()
    {
        healthBase.OnKill -= OnPlayerKill;

        animator.SetTrigger(soPlayerSetup.triggerDeath);
    }

    private void Update()
    {
        IsGrounded();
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
        if (Input.GetKeyDown(KeyCode.Space) && IsGrounded())
        {
            myRigidbody.linearVelocity = Vector2.up * soPlayerSetup.forceJump;
            PlayJumpVFX();
        }
    }


    private void PlayJumpVFX()
    {
        VFXManager.Instance.PlayVFXByType(VFXManager.VFXType.JUMP, transform.position);
    }

}
