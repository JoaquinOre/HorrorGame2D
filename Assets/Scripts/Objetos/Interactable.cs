using UnityEngine;
using UnityEngine.InputSystem;

public abstract class Interactable : MonoBehaviour
{
    public string message = "Press E to pick";
    public bool isDone;
    public GameController controller;
    public bool canInteract;
    [SerializeField] public InputActionReference Interact;

    protected virtual void Start()
    {
        controller = GameObject.FindAnyObjectByType<GameController>();
    }

    // Update is called once per frame
    public virtual string Info()
    {
        return message;
    }
    public virtual void Action() { 
    
        
    }

    public void Update()
    {
        Action();
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.CompareTag("Player") || collision.CompareTag("Mouse"))
        {

            canInteract = true;

        }
    }


    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") || collision.CompareTag("Mouse"))
        {

            canInteract = false;

        }
    }

}
