using UnityEngine;

public class nota : MonoBehaviour
{
    public bool isActive = false;
    [SerializeField] private GameManager gameManager;
    [SerializeField] private dialogueManager dialogueManager;
    [SerializeField] private inventorymanager inventorymanager;
    private Animator animator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    void OnMouseDown()
    {   
        if(gameManager.getUseButton()=="mirar")
        {
            dialogueManager.StartDialogue("Parece una nota normal, tendria que recogerla i mirar que pone",0);
        }

        if(gameManager.getUseButton()=="coger")
        {
            dialogueManager.StartDialogue("'Conseguiste una nota'",-1);
            inventorymanager.addItem(0);
            Destroy(this.gameObject);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
