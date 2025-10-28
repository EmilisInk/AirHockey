using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Puck : MonoBehaviour
{
    public AudioClip puckSound;
    private AudioSource audio;
    void Start()
    {
        audio = GetComponent<AudioSource>();
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        var t = other.relativeVelocity.magnitude / 50;
        audio.volume = Mathf.Lerp(0, 1, t);
        audio.PlayOneShot(puckSound);
    }

}
