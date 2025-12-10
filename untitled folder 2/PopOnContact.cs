using UnityEngine;
using System.Collections;

public class PopOnContact : MonoBehaviour
{
    public AudioClip popSound;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Brick"))
        {
            Destroy(gameObject);
        }

        if (other.CompareTag("Balloon"))
        {
            // Play the sound ON THE BALLOON, not the pin
            AudioSource balloonAudio = other.GetComponent<AudioSource>();
            if (balloonAudio != null && popSound != null)
            {
                balloonAudio.PlayOneShot(popSound);
                //for some reason audio doesn't play otherwise play without this line
                AudioSource.PlayClipAtPoint(popSound, transform.position); 
            }

            // Tell the balloon to pop
            BalloonGrowth balloon = other.GetComponent<BalloonGrowth>();
            if (balloon != null)
            {
                balloon.Pop();
            }

            // Destroy the pin (instantly ok now)
            Destroy(gameObject);
        }
    }

}
