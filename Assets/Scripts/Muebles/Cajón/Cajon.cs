using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Cajon : MonoBehaviour
{
    public Animator animator;
    [SerializeField] private InputActionReference interactAction;
    [SerializeField] private AnimationE E;
    [SerializeField] public GameObject vista;
    [SerializeField] public GameObject objetos;
    [SerializeField] public GameObject mouse;
    private bool canInteract;
    private bool yaAbierto;
    private bool Show = false;
    private Coroutine rutinaSalidaE;

    private void Awake()
    {
        if (animator == null)
            animator = GetComponent<Animator>();

        if (E != null)
            E.gameObject.SetActive(false);

        vista.gameObject.SetActive(false);
        objetos.gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        if (interactAction == null) return;
        interactAction.action.Enable();
        interactAction.action.performed += OnInteractPerformed;
    }

    private void OnDisable()
    {
        if (interactAction == null) return;
        interactAction.action.performed -= OnInteractPerformed;
    }

    public void OnTriggerEnter2D(Collider2D other)
    {
        canInteract = true;

        if (E != null)
        {
            if (rutinaSalidaE != null)
            {
                StopCoroutine(rutinaSalidaE);
                rutinaSalidaE = null;
            }

            E.gameObject.SetActive(true);
            E.PlayStart();
        }
    }

    public void OnTriggerExit2D(Collider2D other)
    {
        canInteract = false;

        if (E != null && gameObject.activeInHierarchy)
        {
            if (rutinaSalidaE != null)
                StopCoroutine(rutinaSalidaE);

            rutinaSalidaE = StartCoroutine(OcultarEDespuesDeAnimacion());
        }
    }

    private IEnumerator OcultarEDespuesDeAnimacion()
    {
       

        yield return E.PlayEndAndWait(0.3f);
        if (E != null)
            E.gameObject.SetActive(false);
        rutinaSalidaE = null;
    }

    private void OnInteractPerformed(InputAction.CallbackContext ctx)
    {

        if (canInteract)
            Open();
    }

    public void Open()
    {
        Debug.Log(yaAbierto);

        if (yaAbierto)
        {
           

            if (Show)
            {
                vista.gameObject.SetActive(false);
                objetos.gameObject.SetActive(false);
                mouse.gameObject.SetActive(false);
                Show = false;
            }
            else {

                vista.gameObject.SetActive(true);
                objetos.gameObject.SetActive(true);
                               
                mouse.gameObject.SetActive(true);

                Show = true;
            }

                
            
        }

        if (!yaAbierto)
        {
            animator.Play("Cajon002", 0, 0f);
            yaAbierto = true;
        }
       
    }
}
