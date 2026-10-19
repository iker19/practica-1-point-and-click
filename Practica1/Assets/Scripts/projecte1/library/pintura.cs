using UnityEngine;

public class pintura : MonoBehaviour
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
            Debug.Log(gameManager.getFlag(2));
            if (gameManager.getFlag(2)==4)
            {
                dialogueManager.StartDialogue("Parece que se puede mover, a ver que hay detras",1);
                gameManager.settFlag(1,1); 
                Destroy(this.gameObject);
            }
            else{dialogueManager.StartDialogue("No se mueve, parece que falta algo",2);}
        }


        if(gameManager.getUseButton()=="mirar")
        {
            dialogueManager.StartDialogue("Una pintura bastante bonita, creo que hay algo detrás",1);  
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
