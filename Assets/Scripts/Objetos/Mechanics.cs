using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Mechanics : Interactable
{
    [Header("Visor estilo Resident Evil")]
    [SerializeField] private GameObject inspectOverlay;
    [SerializeField] private Image artImage;
    [SerializeField] private Sprite itemSprite;
    [SerializeField] private GameObject objeto;
    
    


    

    private bool open;
    public override void Action()
    {
        if (Interact.action.WasPressedThisFrame() && canInteract) {
            if (!open)
            {
                Open();
                open = true;

            }
            else
            {
                Close();
                open = false;
            }
        }
    }

    public void Open() {

        if (inspectOverlay != null)
            inspectOverlay.SetActive(true);

        if (artImage != null && itemSprite != null)
            artImage.sprite = itemSprite;
    }

    public void Close()
    {
        if (inspectOverlay != null)
            inspectOverlay.SetActive(false);

        if (artImage != null)
            artImage.sprite = null;
    }

    public void CogerObjeto(string ItemName, int ammount) {


        controller.AddItem(ItemName, ammount);
        objeto.SetActive(false);
    }

}
