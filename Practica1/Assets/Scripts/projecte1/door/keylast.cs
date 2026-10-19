using UnityEngine;

public class keylast : MonoBehaviour
{
    public bool isActive = false;
    [SerializeField] private GameManager gameManager;
    [SerializeField] private dialogueManager dialogueManager;
    [SerializeField] private inventorymanager inventorymanager;
    private Animator animator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = this.GetComponent<Animator>();
    }

    void OnMouseDown()
    {
        
        if(gameManager.getUseButton()=="usar")
        {

        }

        if(gameManager.getUseButton()=="mirar")
        {
            dialogueManager.StartDialogue("Una llave bastante normal",0);
        }

        if(gameManager.getUseButton()=="coger")
        {
            dialogueManager.StartDialogue("Conseguiste la llave",-1);
            inventorymanager.addItem(5);
            Destroy(this.gameObject);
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
