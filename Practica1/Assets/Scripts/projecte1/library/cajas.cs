using UnityEngine;

public class cajas : MonoBehaviour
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
            dialogueManager.StartDialogue("Mas cajas vacias, no se por que hay tantas",0);
        }

        if(gameManager.getUseButton()=="coger")
        {

        }

        if(gameManager.getUseButton().Contains("cogeritem"))
        {

        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
