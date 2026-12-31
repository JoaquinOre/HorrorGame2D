using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public abstract class DialogueAbstract : MonoBehaviour
{
    public bool didDialogueStart;
    public bool isPlayerRanger;
    private int lineIndex;
    private float typingTime = 0.02f;

    [SerializeField] public GameObject dialoguePanel;
    [SerializeField] public TMP_Text dialogueText;


    [SerializeField, TextArea(4,6)]public string[] dialoguesLines;
    [SerializeField] private InputActionReference interact;

    public void OnEnable()
    {
        if (interact != null)
            Interact(interact);

    }
    public void OnDisable()
    {
        if (interact != null)
            DisableInteraction(interact);

    }

    public virtual void Interact(InputActionReference reference) {

        if (reference != null && reference.action != null)
            reference.action.Enable();
    
    }

    private void DisableInteraction(InputActionReference reference)
    {
        if (reference != null && reference.action != null)
            reference.action.Disable();
    }

    private void NextDialogueLine() {

        lineIndex++;
        if (lineIndex < dialoguesLines.Length)
        {
            StartCoroutine(ShowLine());
        }
        else 
        {
            CloseDialogue();


        }
    }
    private IEnumerator ShowLine() { 
    
        dialogueText.text = string.Empty;
        foreach (char ch in dialoguesLines[lineIndex]) {
            dialogueText.text += ch;
            yield return new WaitForSeconds(typingTime);
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if ((collision.gameObject.CompareTag("Player")) || (collision.gameObject.CompareTag("Mouse")))
        {
            isPlayerRanger = true;

        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {

        if ((collision.gameObject.CompareTag("Player")) || (collision.gameObject.CompareTag("Mouse")))
        {
            isPlayerRanger = false;

        }
    }
    void Update()
    {
        if (isPlayerRanger && interact.action.WasPressedThisFrame()) {

            if (!didDialogueStart)
            {
                StartDialogue();
            }
            else if (dialogueText.text == dialoguesLines[lineIndex])
            {
                NextDialogueLine();

            }
        }
    }
    public virtual void StartDialogue() {

        didDialogueStart = true;
        dialoguePanel.SetActive(true);
        lineIndex = 0;
        StartCoroutine(ShowLine());
    }


    protected virtual void CloseDialogue()
    {
        StopAllCoroutines();
        didDialogueStart = false;
        lineIndex = 0;
        dialoguePanel.SetActive(false);
    }
}
