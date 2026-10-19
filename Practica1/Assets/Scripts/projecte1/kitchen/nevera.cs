using UnityEngine;

public class nevera : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private dialogueManager dialogueManager;
    [SerializeField] private inventorymanager inventorymanager;
    private bool item;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //animator = this.GetComponent<Animator>();
        item = true;
    }

    void OnMouseDown()
    {
        
        if(gameManager.getUseButton()=="usar")
        {

        }


        if(gameManager.getUseButton()=="mirar")
        {
            dialogueManager.StartDialogue("Una nevera bastante grande, dentro hay un cubo de hielo sospechoso",0);
        }

        if(gameManager.getUseButton()=="coger")
        {
            if (item)
            {
                
                item = false;
                inventorymanager.addItem(11);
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
