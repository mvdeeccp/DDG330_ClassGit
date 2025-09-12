using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TPPCamera : MonoBehaviour
{
    [SerializeField] private Transform target;

    [SerializeField] private float distance = 5f;
    [SerializeField] private float height = 2f;
    [SerializeField] private float sensivity = 3f;
    [SerializeField] private float camSpeed = 10f;

    [SerializeField] private float yaw = 0f;
    [SerializeField] private float pitch = 15f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        if (Input.GetKey(KeyCode.LeftAlt))
        {
            Cursor.lockState = CursorLockMode.None;
        }

        yaw += Input.GetAxis("Mouse X") * sensivity;
        pitch -= Input.GetAxis("Mouse Y") * sensivity;
        pitch = Mathf.Clamp(pitch, -30f, 60f);

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0);
        Vector3 offset = rotation * new Vector3(0, 0, -distance);
        Vector3 desiredPosition = target.position + Vector3.up * height + offset;

        transform.position = Vector3.Lerp(transform.position, desiredPosition, camSpeed * Time.deltaTime);

        transform.LookAt(target.position + Vector3.up * height);
    }
}
