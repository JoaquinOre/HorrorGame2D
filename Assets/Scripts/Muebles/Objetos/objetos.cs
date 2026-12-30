using System;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEditor.PlayerSettings;

public class objetos : Objetos
{
    

    public void Update()
    {
        Move();
        ObjetoClave();
    }
    public override void Move()
    {
        if (canInteract && objetoClave == false) {
            if (mouse.clickLeftAction.action.IsPressed()) {

                transform.position = mouse.transform.position;
            }
        }

    }

    public override void ObjetoClave() {
        if (objetoClave) {

            if (canInteract && canGrab)
            {
                if (mouse.clickLeftAction.action.IsPressed())
                {
                    grabbed = true;
                    gameObject.SetActive(false);
                    Debug.Log("cogiste el objeto");
                }
            }

        }
    
    }
    
        
    



}
