using UnityEngine;

public abstract class Objetos : MonoBehaviour
{
    public bool canInteract;
    [SerializeField] public MouseInputs mouse;
    public bool objetoClave;
    public bool Moving;
    public bool grabbed;
    public bool canGrab;
    public Vector2 Pos { get; private set; }

    protected virtual void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Mouse"))
        {
            canInteract = true;
           
        }
        if (other.CompareTag("Objeto")){ 

            canGrab = false;
        }
    }

    protected virtual void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Mouse"))
        {
            canInteract = false;        
        }
        if (other.CompareTag("Objeto")){

            canGrab = true;

        }
    }


    public abstract void Move();

    public abstract void ObjetoClave();
    
    
    
    
    


}
