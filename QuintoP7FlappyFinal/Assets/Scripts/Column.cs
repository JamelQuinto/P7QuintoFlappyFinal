using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Column : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        //check if the bird has passed through the column, if so, call the BirdScored function from the GameControl script
        if (other.GetComponent<bird>() != null)
        {
            GameControl.instance.BirdScored();
        }
    }
}
