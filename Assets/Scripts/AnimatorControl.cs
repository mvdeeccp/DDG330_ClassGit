using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimatorControl : MonoBehaviour
{
    [SerializeField] private int aimLayer = 1;
    [SerializeField] private float aimSpeed = 5f;

    private float aimWeight = 0f;

    bool sprint = false;
    float X;
    float Y;

    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();

        //Cursor.lockState = CursorLockMode.Locked;
        //Cursor.visible = false;
    }

    void Update()
    {
        sprint = Input.GetKey(KeyCode.LeftShift); //Input.GetKey is boolean

        if (sprint == false) Walking();

        else Runing();

        float aimTarget = Input.GetKey(KeyCode.Mouse1) ? 1f : 0f; //? = When press ...(true) : ...(false)
        aimWeight = Mathf.MoveTowards(aimWeight, aimTarget, aimSpeed * Time.deltaTime);

        animator.SetLayerWeight(aimLayer, aimWeight);
    }

    private void Walking()
    {
        X = Input.GetAxisRaw("Horizontal");
        Y = Input.GetAxisRaw("Vertical");

        animator.SetFloat("VelocityX", X, 0.1f, Time.deltaTime);
        animator.SetFloat("VelocityY", Y, 0.1f, Time.deltaTime);
    }

    private void Runing()
    {
        X = Input.GetAxisRaw("Horizontal") * 2;
        Y = Input.GetAxisRaw("Vertical") * 2;

        animator.SetFloat("VelocityX", X, 0.1f, Time.deltaTime);
        animator.SetFloat("VelocityY", Y, 0.1f, Time.deltaTime);
    }
}
