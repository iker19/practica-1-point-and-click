using UnityEngine;

public class keygreen : MonoBehaviour
{
    public bool isActive = false;
    [SerializeField] private GameManager gameManager;
    [SerializeField] private dialogueManager dialogueManager;
    [SerializeField] private inventorymanager inventorymanager;
    private bool item;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        item = true;
    }

    void OnMouseDown()
    {
        
        if(gameManager.getUseButton()=="usar")
        {

        }

        if(gameManager.getUseButton()=="mirar")
        {
            if (item)
            {
                dialogueManager.StartDialogue("Una llave bastante verde, parece importante",0);
            }
            else
            {
                dialogueManager.StartDialogue("Parece que alguien pinto una llave exactamente igual detras de la otra en la pared",0);
            }
            
        }

        if(gameManager.getUseButton()=="coger")
        {
            if (item)
            {
                inventorymanager.addItem(4);
                item = false;
            }
            else
            {
                dialogueManager.StartDialogue("No puedo recoger algo pintado en la pared",0);
            }
            
        }

        if(gameManager.getUseButton().Contains("cogeritem"))
        {
            int item = int.Parse(gameManager.getUseButton().Replace("cogeritem-",""));
            if (inventorymanager.getItem(item).getId() == -1)
            {

                
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
