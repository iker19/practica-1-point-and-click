using UnityEngine;

public class dalvproperties : MonoBehaviour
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
        
        if(!isActive && (gameManager.getUseButton()=="usar"))
        {
            isActive=true;
            animator.SetBool("isUsed", true);
        }
        else if(isActive && (gameManager.getUseButton()=="usar"))
        {
            isActive=false;
            animator.SetBool("isUsed", false);
        }

        if(!isActive && (gameManager.getUseButton()=="mirar"))
        {
            dialogueManager.StartDialogue("test epico",1);
        }

        if(!isActive && (gameManager.getUseButton()=="coger"))
        {
            inventorymanager.addItem(0);
            Destroy(this.gameObject);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
