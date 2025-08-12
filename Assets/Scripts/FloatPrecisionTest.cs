using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FloatPrecisionTest : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        float a = 100000000.11f;
        float b = 100000000.1f;
        float c = 0.1f;
        float d = 0.11f;

        Debug.Log(a == b);
        Debug.Log(d == c);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
