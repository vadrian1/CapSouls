using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Windows;

public class PlayerMovement : MonoBehaviour
{

    public float movementSpeed;
    Transform cameraTransform;
    public InputAction playerControls;
    public float jumpHeight = 2f;
    public float gravity = -9.81f;
    public float jumpBuffer = 0.25f;
    public bool canDoubleJump = false;
    public bool canDash = true;

    // source movement 
    public float accel = 1f;
    public float airSpeedMultiplier;
    public float AirStrafeForce = 12f;
    public float maxAirSpeed = 20f;    // cap on air velocity
    public float dashForce = 1f;
    public float dashTimer = .75f;
    public float iFrameTimer = .5f;
    

    bool doubleJump = false;
    bool firstJump = false;
    bool canDashNow = true;
    bool iFrames = false;
    bool frozen = false;
    float verticalVelocity;
    Vector3 horizontalVelocity;
    Vector3 totalVelocity;
    // CharacterController characterController;
    Rigidbody rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //characterController = GetComponent<CharacterController>();
        rb = GetComponent<Rigidbody>();
        totalVelocity = Vector3.zero;
        canDashNow = true;
        Cursor.lockState = CursorLockMode.Locked;
        cameraTransform = Camera.main.transform;
        EventBus.Subscribe<freezeEvent>(_Freeze);
        EventBus.Subscribe<unfreezeEvent>(_Unfreeze);
    }

    private void OnEnable()
    {
        playerControls.Enable();
    }

    private void OnDisable()
    {
        playerControls.Disable();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (frozen) return;
        horizontalLogic();
        verticalLogic();
        dashLogic();
    }

    void horizontalLogic()
    {
        Vector2 input = playerControls.ReadValue<Vector2>();
        float forwardInput = input.y * movementSpeed;
        float horizontalInput = input.x * movementSpeed;

        Vector3 camForward = cameraTransform.forward;
        Vector3 camRight = cameraTransform.right;
        camForward.y = 0;
        camRight.y = 0;
        camForward.Normalize();
        camRight.Normalize();
        // relative camera direction
        Vector3 forwardRelative = forwardInput * camForward;
        Vector3 rightRelative = horizontalInput * camRight;
        Vector3 playerMovement = forwardRelative + rightRelative;


        if (UtilFuncs.IsGrounded(transform))
        {
            Vector3 wishDir = playerMovement.normalized;
            float wishSpeed = movementSpeed;
            float addSpeed = wishSpeed - rb.linearVelocity.magnitude;

            if (addSpeed > 0)
            {
                Vector3 accelVec = wishDir * Mathf.Min(addSpeed, accel * Time.deltaTime);
                rb.AddForce(accelVec, ForceMode.VelocityChange);
            }
            else
            {
                // Apply friction / slowdown when no input
                Vector3 vel = rb.linearVelocity;
                vel.y = 0;
                rb.AddForce(-vel * 8f * Time.deltaTime, ForceMode.VelocityChange);
            }
        }
        else
        {
            AirMovement(playerMovement.normalized);
        }
    }

    // NOT MY CODE!!! Taken from: https://www.reddit.com/r/Unity3D/comments/dcmvf5/i_replicated_the_source_engines_air_strafing/
    void AirMovement(Vector3 vector3)
    {
        // project the velocity onto the movevector
        Vector3 projVel = Vector3.Project(GetComponent<Rigidbody>().linearVelocity, vector3);

        // check if the movevector is moving towards or away from the projected velocity
        bool isAway = Vector3.Dot(vector3, projVel) <= 0f;

        // only apply force if moving away from velocity or velocity is below MaxAirSpeed
        if (projVel.magnitude < maxAirSpeed || isAway)
        {
            // calculate the ideal movement force
            Vector3 vc = vector3.normalized * AirStrafeForce * airSpeedMultiplier;

            // cap it if it would accelerate beyond MaxAirSpeed directly.
            if (!isAway)
            {
                vc = Vector3.ClampMagnitude(vc, maxAirSpeed - projVel.magnitude);
            }
            else
            {
                vc = Vector3.ClampMagnitude(vc, maxAirSpeed + projVel.magnitude);
            }

            // Apply the force
            GetComponent<Rigidbody>().AddForce(vc, ForceMode.VelocityChange);
        }
    }

    void verticalLogic()
    {
        // Vertical Jump Logic
        bool jumpPressed = Keyboard.current.spaceKey.isPressed;
        bool grounded = UtilFuncs.IsGrounded(transform);

        if (grounded)
        {
            doubleJump = true;

            if (jumpPressed)
            {
                Vector3 v = rb.linearVelocity;
                v.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
                rb.linearVelocity = v;  // directly set vertical jump impulse
                StartCoroutine(JumpBuffer());
            }
        }

        // Double jump
        if (!grounded && jumpPressed && doubleJump && firstJump && canDoubleJump)
        {
            Vector3 v = rb.linearVelocity;
            v.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            rb.linearVelocity = v;
            doubleJump = false;
        }
    }
    IEnumerator JumpBuffer()
    {
        // make sure double jump isn't consumed asap, or used right after jump
        firstJump = false;
        yield return new WaitForSeconds(jumpBuffer);
        firstJump = true;
    }

    public float getHorizontalVelocityMag()
    {
        Vector3 toReturn = rb.linearVelocity;
        toReturn.y = 0;
        return toReturn.magnitude;
    }

    void dashLogic()
    {
        if (Keyboard.current.shiftKey.isPressed && canDashNow)
        {
            StartCoroutine(timeInvincibility());
            if (Keyboard.current.dKey.isPressed)
            {
                Vector3 camRight = cameraTransform.right;
                camRight.y = 0;
                camRight.Normalize();
                rb.AddForce(camRight * dashForce, ForceMode.Impulse);
            }
            else if (Keyboard.current.aKey.isPressed)
            {
                Vector3 camRight = -cameraTransform.right;
                camRight.y = 0;
                camRight.Normalize();
                rb.AddForce(camRight * dashForce, ForceMode.Impulse);
            }
            else if (Keyboard.current.sKey.isPressed)
            {
                Vector3 camForward = -cameraTransform.forward;
                camForward.y = 0;
                camForward.Normalize();
                rb.AddForce(camForward* dashForce, ForceMode.Impulse);
            }
            else
            {
                // default to forward
                Vector3 camForward = cameraTransform.forward;
                camForward.y = 0;
                camForward.Normalize();
                rb.AddForce(camForward * dashForce, ForceMode.Impulse);
            }
            StartCoroutine(dashCooldown());
        }
    }

    IEnumerator dashCooldown()
    {
        canDashNow = false;
        yield return new WaitForSeconds(dashTimer);
        while(!UtilFuncs.IsGrounded(transform))
        {
            yield return null;
        }   // wait until character touches ground to reset dash
        canDashNow = true;
    }

    IEnumerator timeInvincibility()
    {
        iFrames = true;
        yield return new WaitForSeconds(iFrameTimer);
        iFrames = false;
    }

    public bool isDashing()
    {
        return iFrames;
    }

    void _Freeze(freezeEvent pevent)
    {
        if (gameObject == pevent.gameObject) frozen = true;
    }

    void _Unfreeze(unfreezeEvent endevent)
    {
        if (gameObject == endevent.gameObject) frozen = false;
    }
}
