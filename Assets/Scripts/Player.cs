using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        //var position = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        //position.z = 0;

        //transform.position = position;
    }

    private void FixedUpdate()
    {
        var position = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        position.z = 0;

        rb.MovePosition(position);
        Debug.DrawLine(rb.position, position, Color.red, 1f);
    }
}
