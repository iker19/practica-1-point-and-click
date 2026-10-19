using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;



public class inventorymanager : MonoBehaviour
{
    [SerializeField] private Button[] inv;
    [SerializeField] private Sprite[] itemsprites;
    [SerializeField] private int limit;

    private item[] itemlist;
    private item[] fullitemlist;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public void loadInventory()
    {
        int loop = 0;
        foreach (var button in inv)
        {
            button.transform.GetChild(0).GetComponent<Image>().sprite = null;
        }
        
        foreach (var item in itemlist)
        {
            inv[loop].transform.GetChild(0).GetComponent<Image>().sprite = item.getImage();
            loop++;
        }
    }

    public void addItem(int num)
    {
        Debug.Log(num);
        item newitem = fullitemlist[num];
        
        if (itemlist==null)
            {
                itemlist = new item[1];
                itemlist[0] = newitem;
            }
        else{
            if ((itemlist.Length+1)!>limit)
            {
                item[] oldlist = itemlist;
                itemlist = new item[itemlist.Length+1];
                int loop = 0;
                foreach (var item in oldlist)
                {
                    itemlist[loop] = oldlist[loop];
                    loop++;
                }
                itemlist[loop] = newitem;
            }
        }
        
        
        loadInventory();
    }
    public void removeItem(int num)
    {
        for (int a = num; a < itemlist.Length - 1; a++)
        {
            itemlist[a] = itemlist[a + 1];
        }
        Array.Resize(ref itemlist,itemlist.Length-1);
        loadInventory();
        usingItem(0,false);
    }

    public void usingItem(int num, bool status)
    {
        if (status)
        {
            inv[num].transform.GetChild(0).GetComponent<Image>().color = new Color(1f,1f,1f,0.7f);
        }
        else
        {
            foreach (var item in inv)
            {
                Debug.Log(item);
                item.transform.GetChild(0).GetComponent<Image>().color = new Color(1f,1f,1f,1f);
            }
            
        }
        
    }
    public item getItem(int num)
    {
        return itemlist[num];
    }
    public item[] getList()
    {
        return itemlist;
    }
    public void setList(item[] list)
    {
        itemlist = list;
    }
    
    
    void Start()
    {
        fullitemlist = new item[]
        {
            new item (0,"Nota",itemsprites[0],"'Para poder escapar tendras que encontrar la llave, busca en las otras abitaciones como encontrar-la'"),
            new item (1,"LLave estanteria",itemsprites[1],"'Una llave normal, seguramente sirva para abrir algo en el despacho'"),
            new item (2,"LLave armario",itemsprites[2],"'Otra llave normalita, tendre que buscar donde encaja'"),
            new item (3,"Llave cofre roja",itemsprites[3],"'Llave de color rojo, parece improtante'"),
            new item (4,"Llave cofre verde",itemsprites[5],"'Llave de color verde, parece improtante'"),
            new item (5,"Llave cofre azul",itemsprites[4],"'Llave de color azul, parece improtante'"),
            new item (6,"LLave salida",itemsprites[6],"'Una llave vastante grande, definitivamente podre salir con esto'"),
            new item (7,"Libro rojo",itemsprites[7],"'Un libro con la tapa de color rojo'"),
            new item (8,"Libro azul",itemsprites[8],"'Un libro con la tapa de color azul, misteriosamente sigue intacto'"),
            new item (9,"Libro amarillo",itemsprites[9],"'Un libro con la tapa de color amarillo'"),
            new item (10,"Libro verde",itemsprites[10],"'Un libro con la tapa de color verde'"),
            new item (11,"Hielo",itemsprites[11],"'Un cubo de hielo vastante grande, parece que tiene algo dentro, tendria que calentar-lo con algo'"),
        };
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
