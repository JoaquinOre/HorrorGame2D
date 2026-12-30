using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEditor.PlayerSettings;

public class MouseInputs : MonoBehaviour
{
    [SerializeField] public InputActionReference clickLeftAction;  
    [SerializeField] private InputActionReference rightClickAction; 
    [SerializeField] private InputActionReference middleClickAction; 
    [SerializeField] private InputActionReference mousePosition;
    [SerializeField] private GameObject Triangulo;
    [SerializeField] public Camera  camera;



    public Vector2 Pos { get; private set; }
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
        EnableAction(mousePosition);
    }

    private void Update()
    {

        Vector3 mundo = camera.ScreenToWorldPoint(new Vector3(Pos.x, Pos.y, Mathf.Abs(camera.transform.position.z - Triangulo.transform.position.z)));
        mundo.z = Triangulo.transform.position.z;
        Triangulo.transform.position = mundo;

        if (mousePosition != null && mousePosition.action != null)
        {
            Pos = mousePosition.action.ReadValue<Vector2>();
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
