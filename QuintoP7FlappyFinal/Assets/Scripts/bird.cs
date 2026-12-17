using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class bird : MonoBehaviour
{

    public float upforce = 200f;

    private bool isDead = false;
    private Rigidbody2D rb2d;
    private Animator anim;

    public AudioClip flap;
    public AudioClip die;

    AudioSource audiosource;

    // Start is called before the first frame update
    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        audiosource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if (isDead == false)
        {
            if(Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
            {
                rb2d.velocity = Vector2.zero;
                rb2d.AddForce (new Vector2 (0, upforce));

                anim.SetTrigger("Flap");
                //play the flap sound
                PlaySound(flap);
            }
        }
    }

    void OnCollisionEnter2D ()
    {
        //I'm going to set velocity to zero so that the bird stops moving
        rb2d.velocity = Vector2.zero;

        isDead = true;
        anim.SetTrigger("Dead");
        //call the BirdDied function of GameControl script
        GameControl.instance.BirdDied();
        //play the die sound
        PlaySound(die);
    }

    public void PlaySound(AudioClip clip)
    {
        audiosource.PlayOneShot(clip);
    }
}
