using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimationStateController : MonoBehaviour
{
    private Animator animator;
    private int isWalkingHash;
    private int isRunningHash;

    private float velocity = 0.0f;
    private float acceleration = 0.1f;
    private float deceleration = 0.5f;
    private int velocityHash;

    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
        velocityHash = Animator.StringToHash("Velocity");
        //isWalkingHash = Animator.StringToHash("IsWalking");
        //isRunningHash = Animator.StringToHash("IsRunning");

    }

    // Update is called once per frame
    void Update()
    {
        //bool isRunning = animator.GetBool(isRunningHash);
        //bool isWalking = animator.GetBool(isWalkingHash);
        bool forwardPressed = Input.GetKey(KeyCode.W);
        bool runPressed = Input.GetKey(KeyCode.LeftShift) || Input.GetMouseButton(1);

        if (forwardPressed && velocity < 1.0f)
        {
            velocity += Time.deltaTime * acceleration; 
        }

        if (!forwardPressed && velocity > 0.0f)
        {
            velocity -= Time.deltaTime * deceleration;
        }

        if (!forwardPressed && velocity < 0.0f)
        {
            velocity = 0.0f;
        }
            animator.SetFloat(velocityHash, velocity);

        //Just Keypressed wo Blentree
        /*if (!isWalking && forwardPressed)
        {
            animator.SetBool(isWalkingHash, true);
        }
        if (isWalking && !forwardPressed)
        {
            animator.SetBool(isWalkingHash, false) ;
        }
        
        if( !isRunning && (forwardPressed && runPressed))
        {
            animator.SetBool(isRunningHash, true);
        }
        if( isRunning && (!forwardPressed || !runPressed))
        {
            animator.SetBool(isRunningHash, false) ;
        }*/
    }
}
