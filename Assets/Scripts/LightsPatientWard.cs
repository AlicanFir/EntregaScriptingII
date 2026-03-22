using System;
using UnityEngine;

public class LightsPatientWard : MonoBehaviour
{
    [SerializeField] private GameManager gameManagerScript;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            gameManagerScript.lightsOn = false;
            gameManagerScript.playerInSafeArea = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            gameManagerScript.playerInSafeArea = false;
        }
    }
}
