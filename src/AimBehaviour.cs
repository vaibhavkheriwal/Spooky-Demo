using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class AimBehaviour : MonoBehaviour
{
    [SerializeField] Transform player;
    void Update()
    {
        if (player)
        {
            transform.position = player.position + new Vector3(0, 0, 4.5f);
        }
    }
}