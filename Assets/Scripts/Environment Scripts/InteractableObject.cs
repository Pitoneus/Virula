using UnityEngine;

public abstract class InteractableObject : MonoBehaviour
{
    protected void OnEnable()
    {
        GameInput.Instance.OnInteractPerformed += Character_OnInteractPerformed;
    }

    protected void OnDisable()
    {
        GameInput.Instance.OnInteractPerformed -= Character_OnInteractPerformed;
    }

    protected void Character_OnInteractPerformed(object sender, System.EventArgs e)
    {
        Interact();
    }

    protected void Interact() { }
}
