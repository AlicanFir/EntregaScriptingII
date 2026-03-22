using UnityEngine;

public interface IInteractuable
{
    public void Interact()
    {
    }

    public bool ShowMessage(string message)
    {
        return false;
    }
}
