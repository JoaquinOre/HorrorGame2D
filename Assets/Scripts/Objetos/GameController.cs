using UnityEngine;
using System.Collections.Generic;
public class GameController : MonoBehaviour
{
    public Dictionary<string, int> Items = new();
    public List<string> names;
    public List<int> itemsAmmount;
    void Start()
    {
        
    }

    // Update is called once per frame

    public void AddItem(string nameitem, int ammount) 
    {
        if (!Items.ContainsKey(nameitem))
        {

            Items.Add(nameitem, ammount);
        }
        else {

            Items.TryGetValue(nameitem, out int currentAmmount);
            Items[nameitem] = currentAmmount + ammount;
        }
        
        ShowContent();
    }

    public void ShowContent() {

        names = new List<string>();
        itemsAmmount = new List<int>();
        foreach (var item in Items) {
            names.Add(item.Key);
            itemsAmmount.Add(item.Value);
        }
    
    }
}
