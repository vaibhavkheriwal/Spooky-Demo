using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
public class EnemyMovement : MonoBehaviour
{
    [SerializeField] float speed = 1;
    [SerializeField] float followDistance = 1;
    [SerializeField] GameObject effectBoom;
    private bool isSpotted = false;
    private float distance;
    private void Update()
    {
        if (GameObject.FindGameObjectWithTag("Player") != null)
        {
            if (!isSpotted)
            {
                distance = Vector3.Distance(transform.position, GameObject.FindGameObjectWithTag("Player").transform.position);
            }
            else
            {
                FollowPlayer();
            }
            if (distance <= followDistance && !isSpotted)
            {
                FollowPlayer();
                isSpotted = true;
            }
        }
    }
    private void FollowPlayer()
    {
        Vector3 playerPosition = GameObject.FindGameObjectWithTag("Player").transform.position;
        transform.position = Vector3.MoveTowards(transform.position, playerPosition, speed * Time.deltaTime);
        transform.rotation = Quaternion.LookRotation(playerPosition - transform.position);
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.tag == "Player")
        {
            Instantiate(effectBoom, transform.position, Quaternion.identity);
            Destroy(gameObject);
        }
    }
}