using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerJump : MonoBehaviour
{
    // public InputAction jumpAction;
    public float jumpHeight = 2f;
    public float gravity = -9.81f;
    public float jumpBuffer = 0.25f;

    bool doubleJump = false;
    bool firstJump = false;
    float verticalVelocity;
    CharacterController charControls;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        charControls = GetComponent<CharacterController>();
    }
    // Update is called once per frame
    void Update()
    {
        bool jumpPressed = Keyboard.current.spaceKey.isPressed;
        bool grounded = UtilFuncs.IsGrounded(transform);

        if (grounded && verticalVelocity < 0)
        {
            verticalVelocity = -2f;
            doubleJump = true;

            // Instant jump if holding space
            if (jumpPressed)
            {
                verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
                StartCoroutine(JumpBuffer());
            }
        }

        // Double jump in air
        if (!grounded && jumpPressed && doubleJump && firstJump)
        {
            Debug.Log("Double Jump Pressed");
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
            doubleJump = false;
        }

        verticalVelocity += gravity * Time.deltaTime;
        charControls.Move(new Vector3(0, verticalVelocity, 0) * Time.deltaTime);
    }
    
    IEnumerator JumpBuffer()
    {
        // make sure double jump isn't consumed asap, or used right after jump
        firstJump = false;
        yield return new WaitForSeconds(jumpBuffer);
        firstJump = true;
    }
}
