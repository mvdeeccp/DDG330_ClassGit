using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private Animator animator;
    private CharacterController controller;
    private Camera mainCamera;

    private string _strafe = "Strafe";
    private string _speed = "Speed";
    private string _isAiming = "IsAiming";

    [Header("Optimize")]
    [SerializeField] private float walkValue = 0.5f;
    [SerializeField] private float runValue = 1.0f;
    [SerializeField] private int aimLayerIndex = 1;
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float rotationSpeed = 10f;

    //[SerializeField] private float gravityScale = 9.8f;

    void Start()
    {
        animator = GetComponent<Animator>();
        controller = GetComponent<CharacterController>();
        mainCamera = Camera.main;
    }

    void Update()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        bool isRunning = Input.GetKey(KeyCode.LeftShift);
        float moveState = isRunning ? runValue : walkValue;

        float speed = vertical * moveState;
        float strafe = horizontal * moveState;

        animator.SetFloat(_speed, speed, 0.1f, Time.deltaTime);
        animator.SetFloat(_strafe, strafe, 0.1f, Time.deltaTime);

        bool isAiming = Input.GetMouseButton(1);
        animator.SetBool(_isAiming, isAiming);
        animator.SetLayerWeight(aimLayerIndex, isAiming ? 1f : 0f);

        Vector3 camForward = mainCamera.transform.forward;
        Vector3 camRight = mainCamera.transform.right;

        Vector3 groundNormal = Vector3.up;
        camForward = Vector3.ProjectOnPlane(camForward, groundNormal).normalized;
        camRight = Vector3.ProjectOnPlane(camRight, groundNormal).normalized;

        Vector3 move = (camForward * vertical + camRight * horizontal).normalized;

        if (move.magnitude > 0.01f)
        {
            controller.SimpleMove(move * moveSpeed);

            Quaternion targetRotation = Quaternion.LookRotation(camForward);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }
    }
}
