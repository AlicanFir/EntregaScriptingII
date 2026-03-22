using UnityEngine;

public class LeverLogic : MonoBehaviour, IInteractuable
{
    [SerializeField] private GameObject doorToDesapear;
    public void Interact()
    {
        Destroy(doorToDesapear); 
        Destroy(this.gameObject);
    }
}
