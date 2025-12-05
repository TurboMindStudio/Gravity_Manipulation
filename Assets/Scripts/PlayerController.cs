using UnityEngine;
using UnityEngine.InputSystem.XR;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    
    private CharacterController cc;

    [Header("Movement Settings")]
    public float walkSpeed = 4f;
    public float sprintSpeed = 8f;
    public float rotationSpeed = 10f;
    private bool isSprinting;

    [Header("Animation")]
    private Animator _animator;

    [Header("Gravity")]
    public Vector3 gravityDirection = Vector3.down;   
    public float gravityStrength = 20f;
    public float groundedCheckDistance = 1.1f;
    public LayerMask groundMask = ~0;


    public GravityHologramController hologram;


    void Awake()
    {
        cc = GetComponent<CharacterController>();
        if (_animator == null)
            _animator = GetComponent<Animator>();
    }

    void Update()
    {
        Move();


        if (Input.GetKeyDown(KeyCode.Return))
        {
            Vector3 newGravity = hologram.GetSelectedGravity();

            if (newGravity != Vector3.zero)
            {
                gravityDirection = newGravity.normalized;

                RotatePlayerToGravity(gravityDirection);
            }
        }
    }

    void Move()
    {
        float h = Input.GetAxis("WASD_Horizontal");
        float v = Input.GetAxis("WASD_Vertical");

       
        Vector3 move = new Vector3(h, 0f, v);

        if (move.magnitude > 1f)
            move.Normalize();

        isSprinting = Input.GetKey(KeyCode.LeftShift);
        float currentSpeed = isSprinting ? sprintSpeed : walkSpeed;
       
        cc.Move(move * currentSpeed * Time.deltaTime);

        if (move != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(move, Vector3.up);
            transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }

        cc.Move(gravityDirection * gravityStrength * Time.deltaTime);

        float animationSpeed = move.magnitude * (isSprinting ? 1f : 0.5f);
        _animator.SetFloat("Locomotion", animationSpeed, 0.1f, Time.deltaTime);
    }


    void RotatePlayerToGravity(Vector3 newGravity)
    {
       
        Vector3 upDirection = -newGravity;
        Quaternion targetRot = Quaternion.FromToRotation(transform.up, upDirection) * transform.rotation;
        transform.rotation = targetRot;
    }

}
