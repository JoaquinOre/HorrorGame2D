using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Door : MonoBehaviour
{
    public bool isClosed;
    [SerializeField] InputActionReference Interact;
    [SerializeField] PlayerObject playerObject;
    Animator animator;
    private bool canInteract; 
    void Start()
    {
        animator = GetComponent<Animator>();
        animator.Play("Close");
    }


    protected virtual void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            canInteract = true;

        }
    
    }

    protected virtual void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            canInteract = false;
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Interact.action.WasPressedThisFrame() && canInteract) {
            if (isClosed && playerObject.Key)
            {

                animator.Play("Open");
                NextEscene();

            }
            else if (!isClosed) {

                animator.Play("Open");
                NextEscene();
            }
        }

    }


    private IEnumerator NextEscene() { 


    
        yield return new WaitForSeconds(2);
        Debug.Log("cambiaste de scena");
    
    }
}
