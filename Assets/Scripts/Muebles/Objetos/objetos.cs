using UnityEngine;

public class objetos : Objetos
{
    private bool grab;

    public void Update()
    {
        if (grab)
        {
            Move();
            if (mouse != null && mouse.clickLeftAction.action.WasReleasedThisFrame())
                grab = false;
            return;
        }

        Grab();
        ObjetoClave();
    }

    public override void Move()
    {
        if (mouse != null)
            transform.position = mouse.transform.position;
    }

    public void Grab()
    {
        if (!canInteract || objetoClave || mouse == null) return;

        if (mouse.clickLeftAction.action.WasPressedThisFrame())
            grab = true;
    }

    public override void ObjetoClave()
    {
        if (!objetoClave || !canInteract || !canGrab || mouse == null) return;

        if (mouse.clickLeftAction.action.WasPressedThisFrame())
        {
            grabbed = true;
            gameObject.SetActive(false);
            Debug.Log("cogiste el objeto");
        }
    }
}
