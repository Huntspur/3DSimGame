using System;
using Unity.VisualScripting;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField]
    private float moveSpeed = 10f;
    [SerializeField]
    private float verticalSpeed = 10f;
    [SerializeField]
    private Vector3 moveVector;
    [SerializeField]
    private float rotateSpeed = 90f;
    [SerializeField]
    private float minPitch = 10f;
    [SerializeField]
    private float maxPitch = 80f;

    private float yaw;
    private float pitch;

    void Start()
    {
        yaw = transform.eulerAngles.y;
        pitch = Mathf.Clamp(transform.eulerAngles.x, minPitch, maxPitch);
        moveVector = new Vector3(0, 0, 0);
    }

    private void Update()
    {
        Rotate();
        Move();
    }
    private void Rotate()
    {
        float yawInput = 0f;
        float pitchInput = 0f;

        if (Input.GetKey(KeyCode.RightArrow)) 
        {
            yawInput += 1f;
        }
        if (Input.GetKey(KeyCode.LeftArrow)) 
        { 
            yawInput -= 1f;
        }
        if (Input.GetKey(KeyCode.DownArrow)) //positive pitch is looking down, negative pitch is looking up???
        {
            pitchInput += 1f;
        }
        if (Input.GetKey(KeyCode.UpArrow))
        {
            pitchInput -= 1f;
        }

        yaw += yawInput * rotateSpeed * Time.deltaTime;
        pitch = Mathf.Clamp(pitch + pitchInput * rotateSpeed * Time.deltaTime, minPitch, maxPitch);

        transform.rotation = Quaternion.Euler(pitch, yaw, 0f);

    }
    private void Move()
    {
        float x = 0f;
        float z = 0f;
        float y = 0f;

        if (Input.GetKey(KeyCode.D))
        {
            x += 1f;
        }

        if (Input.GetKey(KeyCode.A))
        { 
            x -= 1f;
        }

        if (Input.GetKey(KeyCode.W))
        {
            z += 1f;
        }
        if (Input.GetKey(KeyCode.S))
        {
            z -= 1f; 
        }

        if (Input.GetKey(KeyCode.Space))
        { 
            y += 1f;
        }
        if (Input.GetKey(KeyCode.LeftShift))
        {
            y -= 1f;
        }

        Quaternion yawRotation = Quaternion.Euler(0f, yaw, 0f);
        Vector3 horizontal = yawRotation * new Vector3(x, 0f, z);
        if (horizontal.sqrMagnitude > 1f)
        {
            horizontal.Normalize();
        }

        transform.position += horizontal * moveSpeed * Time.deltaTime;
        transform.position += Vector3.up * y * verticalSpeed * Time.deltaTime;
    }

    
}