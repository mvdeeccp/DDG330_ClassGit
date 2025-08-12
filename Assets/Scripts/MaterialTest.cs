using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MaterialTest : MonoBehaviour
{
    private Renderer _renderer;

    private void Awake()
    {
        _renderer = GetComponent<Renderer>();
    }

    // Start is called before the first frame update
    void Start()
    {
        _renderer.material.color = Color.blue; //แก้สีแค่ตัวเดียว new copy 
       // _renderer.sharedMaterial.color = Color.blue; // แก้สีทั้งหมด แก้แล้วแก้ทั้งตัว Material
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
