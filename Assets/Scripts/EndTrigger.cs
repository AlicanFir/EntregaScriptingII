using System;
using UnityEngine;

public class EndTrigger : MonoBehaviour
{
    [SerializeField] private GameObject youWinScene;
    private void OnTriggerEnter(Collider other)
    {
        youWinScene.SetActive(true);
        Time.timeScale = 0;
        Cursor.lockState = CursorLockMode.Confined;
    }
}
