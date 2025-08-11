using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] float speed = 1;
    [SerializeField] GameObject walkEffect;
    private Rigidbody playerBody;
    private void Start()
    {
        playerBody = GetComponent<Rigidbody>();
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.D))
        {
            Instantiate(walkEffect, transform.position, Quaternion.identity);
        }
        if (Input.GetKey(KeyCode.D))
        {
            playerBody.velocity = new Vector3(0, 0, speed);
            playerBody.rotation = Quaternion.Euler(0, 0, 0);
        }
        else if (Input.GetKey(KeyCode.A) && transform.position.z > -16)
        {
            playerBody.velocity = new Vector3(0, 0, -speed);
            playerBody.rotation = Quaternion.Euler(0, 180, 0);
        }
        else if (Input.GetKey(KeyCode.W) && transform.position.x > -4)
        {
            playerBody.velocity = new Vector3(-speed, 0, 0);
            playerBody.rotation = Quaternion.Euler(0, -90, 0);
        }
        else if (Input.GetKey(KeyCode.S) && transform.position.x < 2)
        {
            playerBody.velocity = new Vector3(speed, 0, 0);
            playerBody.rotation = Quaternion.Euler(0, 90, 0);
        }
        else
        {
            playerBody.velocity = new Vector3(0, 0, 0);
        }
    }
}