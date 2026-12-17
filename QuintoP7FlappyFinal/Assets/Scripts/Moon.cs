using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Moon : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //creating a code that bobs the moon up and down from its original position (-5, -2, 0)
        float bobbing = Mathf.Sin(Time.time) * 0.5f;
        transform.position = new Vector3(-5, -2 + bobbing, 0);
    }
}
