using Unity.VisualScripting;
using UnityEngine;

public class KeyLogic : MonoBehaviour, IInteractuable
{
    [SerializeField] private GameManager gameManagerScript;

    public void Interact()
    {
        Debug.Log("Soy una llave");
        gameManagerScript.doorsOpen = true;
        Destroy(this.gameObject);
    }
    
    public bool ShowMessage(string message)
    {
        return false;
    }
}
