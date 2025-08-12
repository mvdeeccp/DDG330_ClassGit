using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    //private Vector3 _mouseOrigin;	// Position of cursor when mouse dragging starts
    //private bool _isRotating;	// Is the camera being rotated?

    /*public Camera playerCamera;
    public float lookSpeed = 2f;
    public float lookXLimit = 100f;
    private float rotationX = 0;*/

    private float _sensitivityX = 50f;
    private float _sensitivityY = 50f;

    //public Transform _orientation; //Scope the angle of perspective

    private float _rotationX;
    private float _rotationY;
    

    void Update()
    {
        //Look up and down by mouse
        float mouseX = Input.GetAxisRaw("Mouse X") * Time.deltaTime * _sensitivityX;
        float mouseY = Input.GetAxisRaw("Mouse Y") * Time.deltaTime * _sensitivityY;

        _rotationY += mouseX;
        _rotationX -= mouseY;
        _rotationX = Mathf.Clamp(_rotationX, -90f , 90f);

        transform.localRotation = Quaternion.Euler(_rotationX, _rotationY , 0f);
        //transform.rotation = Quaternion.Euler(_rotationX, _rotationY, 0); // this line will make it can be only Left Right
        transform.Rotate(Vector3.up * mouseX);

        /*rotationX += -Input.GetAxis("Mouse Y") * lookSpeed;
        rotationX = Mathf.Clamp(rotationX, -lookXLimit, lookXLimit);
        playerCamera.transform.localRotation = Quaternion.Euler(rotationX, 0, 0);
        transform.rotation *= Quaternion.Euler(0, Input.GetAxis("Mouse X") * lookSpeed, 0);*/

        //WASD for forward backward left right
        Vector3 _moveDir = new Vector3(0,0,0);

        if (Input.GetKey(KeyCode.W)) _moveDir.z = 1;
        if (Input.GetKey(KeyCode.S)) _moveDir.z =-1;
        if(Input.GetKey(KeyCode.D)) _moveDir.x = 1;
        if(Input.GetKey(KeyCode.A)) _moveDir.x = -1;
        _moveDir.Normalize();

        float _moveSpeed = 5f;

        //Left Mouse for Up and Right Mouse for Down
        if (Input.GetMouseButton(0))
            transform.position += Vector3.up * _moveSpeed * Time.deltaTime;

        if (Input.GetMouseButton(1))
            transform.position += Vector3.down * _moveSpeed * Time.deltaTime;

        //transform.position += _moveDir * _moveSpeed * Time.deltaTime; // this code is global direction
        Vector3 localMove = transform.TransformDirection(_moveDir);
        transform.position += localMove * _moveSpeed * Time.deltaTime;

      /*
        // Get the left mouse button
        if (Input.GetMouseButtonDown(0))
        {
            // Get mouse origin
            _mouseOrigin = Input.mousePosition;
            _isRotating = true;
        }

        if (_isRotating)
        {
            Vector3 pos = Camera.main.ScreenToViewportPoint(Input.mousePosition - _mouseOrigin);

            transform.RotateAround(transform.position, transform.right, -pos.y);
            transform.RotateAround(transform.position, Vector3.up, pos.x);
        }*/

    }
    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        //Cursor.visible = false;
    }
}
