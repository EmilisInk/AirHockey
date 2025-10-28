using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    private Rigidbody2D rb;
    public float speed = 15f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Confined;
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

        position = Vector3.MoveTowards(rb.position, position, speed * Time.fixedDeltaTime);

        if (position.x < 0.5f) position.x = 0.5f;

        rb.MovePosition(position);
        Debug.DrawLine(rb.position, position, Color.red, 1f);
    }
}
