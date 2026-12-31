using UnityEngine;
using UnityEngine.UI;

public class Dialogue : DialogueAbstract
{
    [Header("Visor estilo Resident Evil")]
    [SerializeField] private GameObject inspectOverlay;
    [SerializeField] private Image artImage;
    [SerializeField] private Sprite itemSprite;

    public override void StartDialogue()
    {
        if (inspectOverlay != null)
            inspectOverlay.SetActive(true);

        if (artImage != null && itemSprite != null)
            artImage.sprite = itemSprite;

        base.StartDialogue();
    }

    protected override void CloseDialogue()
    {
        if (inspectOverlay != null)
            inspectOverlay.SetActive(false);

        base.CloseDialogue();
    }
}
