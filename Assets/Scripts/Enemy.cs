using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float speed = 15f;
    public Transform target;
    private Rigidbody2D rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        var pos = Vector3.MoveTowards(transform.position, target.position, speed * Time.fixedDeltaTime);

        if(pos.x > -0.5f) pos.x = -0.5f;

        rb.MovePosition(pos);
    }

}
