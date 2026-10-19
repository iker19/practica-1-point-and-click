using UnityEngine;

public class estanteria1 : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private dialogueManager dialogueManager;
    [SerializeField] private inventorymanager inventorymanager;
    private bool llave;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //animator = this.GetComponent<Animator>();
        llave = false;
    }

    void OnMouseDown()
    {
        
        if(gameManager.getUseButton()=="usar")
        {

        }


        if(gameManager.getUseButton()=="mirar")
        {
            if (gameManager.getFlag(3) == 1)
            {
                dialogueManager.StartDialogue("El armario esta abierto, podria ver que hay dentro",0);
            }else
            {
                dialogueManager.StartDialogue("El armario esta cerrado, tendria que encontrar la llave",0);
            }
            
        }

        if(gameManager.getUseButton()=="coger")
        {
            if (gameManager.getFlag(3) == 1)
            {
                if (!llave)
                {
                    dialogueManager.StartDialogue("Dentro del armario hay una llave",0);
                    inventorymanager.addItem(5);
                    llave = true;
                }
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
