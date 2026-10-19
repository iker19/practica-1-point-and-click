using UnityEngine;

public class key2 : MonoBehaviour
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
            dialogueManager.StartDialogue("Otra llave bastante normal, seguramente sea para otra sala",0);
        }

        if(gameManager.getUseButton()=="coger")
        {
            inventorymanager.addItem(2);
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
