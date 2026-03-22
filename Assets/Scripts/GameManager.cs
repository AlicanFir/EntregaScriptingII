using System;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public bool doorsOpen = false;
    public bool lightsOn;

    public bool playerInSafeArea = false;

    [SerializeField] private Door door1;
    [SerializeField] private Door door2;

    [SerializeField] private GameObject gameOverScreen;
    [SerializeField] private ThirdPersonController thirdPersonControllerScript;

    private void Awake()
    {
        Time.timeScale = 1;
        if (SceneManager.GetActiveScene().buildIndex == 1)
        {
            Cursor.lockState = CursorLockMode.Locked;
        }
        else
        {
            Cursor.lockState = CursorLockMode.Confined;
        }
    }

    private void Update()
    {
        if (doorsOpen)
        {
            door1.isLocked = false;
            door2.isLocked = false;
        }
    }

    public void GameOver()
    {
        Time.timeScale = 0;
        thirdPersonControllerScript.canMove = false;
        thirdPersonControllerScript.canRotate = false; //implementar en thirdperson
        
        Cursor.lockState = CursorLockMode.Confined; //libero el cursor
        gameOverScreen.SetActive(true); //gameoveractive
    }
    
}
