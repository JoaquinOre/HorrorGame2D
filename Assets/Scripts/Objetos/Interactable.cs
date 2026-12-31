using UnityEngine;

public abstract class Interactable : MonoBehaviour
{
    public string message = "Press E to pick";
    public bool isDone;
    public GameController controller;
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
}
