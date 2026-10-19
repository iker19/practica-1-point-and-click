using UnityEngine;

public class keyred : MonoBehaviour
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
            dialogueManager.StartDialogue("Una llave roja, seguramente es bastante importante",0);
        }

        if(gameManager.getUseButton()=="coger")
        {
            inventorymanager.addItem(3);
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
