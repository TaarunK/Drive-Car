using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private float forwardInput;
    private float horizontalInput;
    public float speed = 20.0f;
    public float rotationSpeed = 5;
    public Camera activeCamera;
    public Camera inactiveCamera;
    private Camera tempCamera;

    void Start()
    {
        Debug.Log("Press C to change your perspective.");
    }

    // Update is called once per frame
    void Update()
    {
        // Player movement left to right
        forwardInput = Input.GetAxis("Vertical");
        transform.Translate(Vector3.forward * Time.deltaTime * speed * forwardInput);

        horizontalInput = Input.GetAxis("Horizontal");
        transform.Rotate(Vector3.up * Time.deltaTime * rotationSpeed * horizontalInput);


        if (Input.GetKeyDown(KeyCode.C))
        {
            ChangeCamera();
        }



    }

    void ChangeCamera()
    {
        inactiveCamera.gameObject.SetActive(true);
        activeCamera.gameObject.SetActive(false);

        tempCamera = activeCamera;
        activeCamera = inactiveCamera;
        inactiveCamera = tempCamera;
    }
}
