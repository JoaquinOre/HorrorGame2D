using UnityEngine;
using UnityEngine.InputSystem;

public class Door : Interactable
{
    [SerializeField] private string requiredItemName = "Key";
    [SerializeField] private string lockedMessage = "Necesitas una llave.";
    [SerializeField] private string openedMessage = "La puerta ya está abierta.";
    [SerializeField] private InputActionReference interact;

    Animator animator;

    protected override void Start()
    {
        base.Start();
        
            
        animator = GetComponent<Animator>();
        animator.Play("Close");
    }
    public override string Info()
    {
        if (isDone) return openedMessage;
        return message;
    }

    public override void Action()
    {
        if (isDone) return;

        if (controller != null &&
            controller.Items.TryGetValue(requiredItemName, out int count) &&
            count > 0)
        {
            if (interact.action.WasPressedThisFrame() && canInteract)
            {
                isDone = true;
                Debug.Log("Puerta abierta con " + requiredItemName);
                animator.Play("Open");
            }
        }
        else
        {
            if (interact.action.WasPressedThisFrame() && canInteract)
                Debug.Log(lockedMessage);
        }
    }
}
