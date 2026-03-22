using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class Door : MonoBehaviour, IInteractuable //es interactuable
{
    [Header("Debug")] [SerializeField] private bool interact;

    [SerializeField] public bool isLocked = false;
    private bool isOpen = false;
    private Animator anim;

    [SerializeField] private string message;
    
    private void Awake()
    {
        anim = GetComponent<Animator>();
    }

    public void Interact() //Logic
    {
        Debug.Log("Soy una puerta");
        if (isLocked)
        {
            ShowMessage(message);
        }
        else
        {
            DoorLogic();
        }
        
    }

    private void DoorLogic()
    {
        if (!isOpen)
        {
            anim.SetBool("OpenDoor", true);
        }
        else
        {
            anim.SetBool("OpenDoor", false);
        }

        isOpen = !isOpen;
        StartCoroutine(Wait());
    }


    public bool ShowMessage(string message)
    {
        return false;
    }

    private IEnumerator Wait()
    {
        yield return new WaitForSeconds(1); 
    }
    
}
