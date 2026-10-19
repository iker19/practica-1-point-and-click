using UnityEngine;

public class pintura1 : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private dialogueManager dialogueManager;
    [SerializeField] private inventorymanager inventorymanager;
    private Animator animator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //animator = this.GetComponent<Animator>();
    }

    void OnMouseDown()
    {
        
        if(gameManager.getUseButton()=="usar")
        {

        }


        if(gameManager.getUseButton()=="mirar")
        {
            dialogueManager.StartDialogue("Una foto de unas librerias, parece una pista",1);  
        }

        if(gameManager.getUseButton()=="coger")
        {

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
