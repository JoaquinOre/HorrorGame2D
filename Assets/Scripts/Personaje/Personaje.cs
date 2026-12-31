using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class Personaje : MonoBehaviour
{
    [SerializeField] public float maxSpeed = 10f;
    [SerializeField] public float acceleration = 22f;
    [SerializeField] public float turnSnapSpeed = 2f; 
    [SerializeField] private InputActionReference move;
     

    private Rigidbody2D rb;
    private Vector2 moveDirection;
    private float currentSpeed;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void OnEnable()
    {
        if (move != null)
            move.action.Enable();
    }

    private void OnDisable()
    {
        if (move != null)
            move.action.Disable();
    }

    private void Update()
    {
        moveDirection = move != null ? move.action.ReadValue<Vector2>() : Vector2.zero;
    }

    private void FixedUpdate()
    {
        if (rb == null) return;

        float inputX = moveDirection.x;

        if (Mathf.Approximately(inputX, 0f))
        {
            currentSpeed = 0f;
        }
        else
        {
            float targetSpeed = inputX * maxSpeed;

            if (currentSpeed != 0f && Mathf.Sign(currentSpeed) != Mathf.Sign(targetSpeed))
            {
                currentSpeed = Mathf.Sign(targetSpeed) * Mathf.Min(turnSnapSpeed, maxSpeed);
            }

            currentSpeed = Mathf.MoveTowards(
                currentSpeed,
                targetSpeed,
                acceleration * Time.fixedDeltaTime
            );
        }

        Vector2 pos = rb.position;
        pos.x += currentSpeed * Time.fixedDeltaTime;
        rb.MovePosition(pos);
    }
}
