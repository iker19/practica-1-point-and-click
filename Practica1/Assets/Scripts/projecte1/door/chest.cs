using UnityEngine;

public class chest : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private dialogueManager dialogueManager;
    [SerializeField] private inventorymanager inventorymanager;
    private Animator animator;
    private bool item;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = this.GetComponent<Animator>();
        item = true;
    }

    void OnMouseDown()
    {
        
        if(gameManager.getUseButton()=="usar")
        {

        }


        if(gameManager.getUseButton()=="mirar")
        {
            if (gameManager.getFlag(0)==3)
            {
                if (item)
                {
                    dialogueManager.StartDialogue("A ver que hay dentro",0);
                }
                else
                {
                    dialogueManager.StartDialogue("Esta vacio",0);
                }
            }
            else{dialogueManager.StartDialogue("Un cofre cerrado parece importante",0);}
        }

        if(gameManager.getUseButton()=="coger")
        {
            if (gameManager.getFlag(0)==3)
            {
                if (item)
                {
                    animator.SetBool("opened",true);
                    item=false;
                    dialogueManager.StartDialogue("Dentro hay una llave bastante grande",1);
                    inventorymanager.addItem(6);
                }
                else{dialogueManager.StartDialogue("No encuentro nada mas dentro",0);}
            }
            else{dialogueManager.StartDialogue("No parece que se puedra abrir haora",0);}
            
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

}
