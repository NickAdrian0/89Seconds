using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class PlayerMoviment : MonoBehaviour
{
    public float velocity = 10.0f;
    public float rotacao = 90.0f;
    public Transform cameraTransform;
    private float verticalRotation = 0.0f;
    public float verticalLimit = 80f;
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }
    void Update()
    {
        float x = Input.GetAxis("Horizontal");
        float y = Input.GetAxis("Vertical");
        float mouseX = Input.GetAxis("Mouse X");
        float mouseY = Input.GetAxis("Mouse Y");
        Vector3 dir = new Vector3(x, 0, y) * velocity;
        transform.Translate(dir * Time.deltaTime);

        transform.Rotate(new Vector3(0, mouseX * rotacao * Time.deltaTime, 0));
        verticalRotation -= mouseY * rotacao * Time.deltaTime;
        verticalRotation = Mathf.Clamp(verticalRotation, -verticalLimit, verticalLimit);
        cameraTransform.localRotation = Quaternion.Euler(verticalRotation, 0, 0);
    }
}
