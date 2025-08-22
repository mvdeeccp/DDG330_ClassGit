using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Animation : MonoBehaviour
{
    private Animator _animation;
    // Start is called before the first frame update
    void Start()
    {
        _animation = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if ( _animation != null)
        {
            if (Input.GetKeyDown(KeyCode.V))
            {
                _animation.SetTrigger("Jump");
            }
            if (Input.GetKeyDown(KeyCode.B))
            {
                _animation.SetTrigger("Run");
            }
        }
    }
}
