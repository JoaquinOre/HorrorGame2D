using UnityEngine;
using UnityEngine.InputSystem;

public class MouseInputs : MonoBehaviour
{
    [SerializeField] public InputActionReference clickLeftAction;
    [SerializeField] private InputActionReference rightClickAction;
    [SerializeField] private InputActionReference middleClickAction;
    [SerializeField] private InputActionReference mousePosition;
    [SerializeField] private GameObject Triangulo;
    [SerializeField] public Camera camera;
    [SerializeField] public Animator animator;

    public bool IsHoldingClick { get; private set; }
    public Vector2 Pos { get; private set; }

    private void Awake()
    {
        if (animator == null)
            animator = GetComponent<Animator>();

        if (animator != null)
            animator.Play("mouseIdle");
    }

    private void OnEnable()
    {
        EnableAction(clickLeftAction);
        EnableAction(rightClickAction);
        EnableAction(middleClickAction);
        EnableAction(mousePosition);
    }

    private void OnDisable()
    {
        DisableAction(clickLeftAction);
        DisableAction(rightClickAction);
        DisableAction(middleClickAction);
        DisableAction(mousePosition);
    }

    private void Update()
    {
        if (mousePosition != null && mousePosition.action != null)
            Pos = mousePosition.action.ReadValue<Vector2>();

        if (camera != null && Triangulo != null)
        {
            float distanciaZ = Mathf.Abs(camera.transform.position.z - Triangulo.transform.position.z);
            Vector3 mundo = camera.ScreenToWorldPoint(new Vector3(Pos.x, Pos.y, distanciaZ));
            mundo.z = Triangulo.transform.position.z;
            Triangulo.transform.position = mundo;
        }

        if (clickLeftAction != null && clickLeftAction.action != null)
        {
            if (clickLeftAction.action.WasPressedThisFrame())
            {
                IsHoldingClick = true;
                if (animator != null)
                    animator.Play("mouseClick");
            }
            else if (clickLeftAction.action.WasReleasedThisFrame())
            {
                IsHoldingClick = false;
                if (animator != null)
                    animator.Play("mouseIdle");
            }
        }
    }

    private static void EnableAction(InputActionReference reference)
    {
        if (reference != null && reference.action != null)
            reference.action.Enable();
    }

    private static void DisableAction(InputActionReference reference)
    {
        if (reference != null && reference.action != null)
            reference.action.Disable();
    }
}
