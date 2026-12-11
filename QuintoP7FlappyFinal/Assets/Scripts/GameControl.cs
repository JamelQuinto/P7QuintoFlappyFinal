using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameControl : MonoBehaviour
{
    //Creating the variables I need for this script
    public GameObject gameOverText;
    public bool gameOver = false;

    public static GameControl instance;

    public float scrollSpeed = -1.5f;

    void Awake()
    {
        //check if instance already exists
        if (instance == null)
        {
            //if not, set instance to this
            instance = this;
        }
        //if instance already exists and it's not this:
        else if (instance != this)
        {
            //Then destroy this. This enforces our singleton pattern, meaning there can only ever be one instance of a GameControl.
            Destroy(gameObject);
        }
    }


    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //check if the game is over and the player presses the space bar or left mouse button to restart the game
        if (gameOver == true && (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0)))
        {
            //reload the current scene
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    public void BirdDied()
    {
        //set the game over text to active
        gameOverText.SetActive(true);
        gameOver = true;
    }
}
