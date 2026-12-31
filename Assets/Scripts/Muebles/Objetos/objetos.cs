using UnityEngine;

public class objetos : Objetos
{
    public static objetos CurrentGrabbed { get; private set; }

    [Header("Prioridad visual en el cajón")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private LayerMask blockingMask; // Capa de objetos movibles que pueden tapar
    [SerializeField] PlayerObject playerObject;

    private bool grab;

    protected virtual void Awake()
    {
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void OnDisable()
    {
        if (CurrentGrabbed == this)
            CurrentGrabbed = null;
        grab = false;
    }

    public void Update()
    {
        if (mouse == null || mouse.clickLeftAction == null || mouse.clickLeftAction.action == null)
            return;

        // 1. Si ESTE objeto está agarrado, solo se mueve o se suelta él.
        if (grab)
        {
            Move();
            if (mouse.clickLeftAction.action.WasReleasedThisFrame())
            {
                grab = false;
                if (CurrentGrabbed == this)
                    CurrentGrabbed = null;
            }
            return;
        }

        // 2. Si OTRO objeto ya está agarrado, no hacemos nada aquí.
        if (CurrentGrabbed != null)
            return;

        if (!canInteract)
            return;

        if (!mouse.clickLeftAction.action.WasPressedThisFrame())
            return;

        // 3. Evitar agarrar si este objeto es el de más arriba o si es clave tapado.
        if (!IsTopmostUnderMouse())
            return;

        if (objetoClave)
        {
            if (IsCoveredByMovable())
                return;

            ObjetoClave();
        }
        else
        {
            Grab();
        }
    }

    private bool IsTopmostUnderMouse()
    {
        Vector2 worldPos = mouse.transform.position;
        Collider2D[] hits = Physics2D.OverlapPointAll(worldPos);
        if (hits == null || hits.Length == 0)
            return false;

        objetos best = null;
        int bestOrder = int.MinValue;

        foreach (var hit in hits)
        {
            if (!hit.TryGetComponent(out objetos candidate))
                continue;

            int order = candidate.GetSortingScore();
            if (order > bestOrder)
            {
                bestOrder = order;
                best = candidate;
            }
        }

        return best == this;
    }

    private bool IsCoveredByMovable()
    {
        if (blockingMask.value == 0)
            return false;

        Collider2D hit = Physics2D.OverlapPoint(mouse.transform.position, blockingMask);
        return hit != null && hit.gameObject != gameObject;
    }

    private int GetSortingScore()
    {
        if (spriteRenderer == null)
            return 0;

        return SortingLayer.GetLayerValueFromID(spriteRenderer.sortingLayerID) * 10000
               + spriteRenderer.sortingOrder;
    }

    public override void Move()
    {
        transform.position = mouse.transform.position;
    }

    public void Grab()
    {
        grab = true;
        CurrentGrabbed = this;
    }

    public override void ObjetoClave()
    {
        if (!canGrab) return;


        grabbed = true;
        gameObject.SetActive(false);
        playerObject.Key = true;
        Debug.Log("cogiste el objeto");
    }
}
