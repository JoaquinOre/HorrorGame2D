using UnityEngine;
using UnityEngine.InputSystem;

public class Items : Interactable
{
    public string ItemName;
    public int ItemID;
    public GameObject ItemPrefab;
    public int ammount;

    protected override void Start()
    {
        base.Start();
    }
    public override void Action() {

        if (canInteract && Interact.action.WasPressedThisFrame())
        {
            controller.AddItem(ItemName, ammount);
            ItemPrefab.SetActive(false);
        }

    }

    


}
