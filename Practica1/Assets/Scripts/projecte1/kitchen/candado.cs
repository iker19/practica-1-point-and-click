using UnityEngine;

public class candado : MonoBehaviour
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
            dialogueManager.StartDialogue("Un candado normal, si lo abro podre ver que hay dentro de el armario",0);
        }

        if(gameManager.getUseButton()=="coger")
        {

        }

        if(gameManager.getUseButton().Contains("cogeritem"))
        {
            int item = int.Parse(gameManager.getUseButton().Replace("cogeritem-",""));
            if (inventorymanager.getItem(item).getId() == 2)
            {
                dialogueManager.StartDialogue("'La llave encaja, quitas el candado'",-1);
                gameManager.settFlag(3,1);
                Destroy(this.gameObject);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
