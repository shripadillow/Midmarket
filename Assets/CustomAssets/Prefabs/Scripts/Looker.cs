using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Looker : MonoBehaviour
{
    public Transform looker, player;

    void Update()
    {
        // Point the object at the world origin (0,0,0)
        looker.LookAt(new Vector3(transform.position.x, transform.position.y, player.position.z));
    }
}