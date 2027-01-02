using UnityEngine;

public class Objeto2 : MonoBehaviour
{
    public string ItemName;
    public int ammount;
    [SerializeField] public Mechanics objeto;




    public void OnClick() {

        objeto.CogerObjeto(ItemName, ammount);
    }
}
