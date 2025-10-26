using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Goals : MonoBehaviour
{
    public bool player1;

    private void OnTriggerExit2D(Collider2D other)
    {

        if(other.CompareTag("Puk"))
        {
            if (player1)
            {
                Score.instance.AddScore(0, 1);
            }
            else
            {
                Score.instance.AddScore(1, 0);
            }

            other.gameObject.GetComponent<Rigidbody2D>().velocity = Vector2.zero;
            other.transform.position = Vector3.zero;
        }
    }
}
