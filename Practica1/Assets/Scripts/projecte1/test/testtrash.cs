using UnityEngine;

public class testtrash : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private dialogueManager dialogueManager;
    [SerializeField] private inventorymanager inventorymanager;

    void OnMouseDown()
    {
        if(gameManager.getUseButton()=="usar")
        {
            dialogueManager.StartDialogue("test epico segundo",1);
        }

        if(gameManager.getUseButton()=="mirar")
        {
            dialogueManager.StartDialogue("solo pa provar cosas",1);
        }

        if(gameManager.getUseButton().Contains("cogeritem"))
        {
            int item = int.Parse(gameManager.getUseButton().Replace("cogeritem-",""));
            if (inventorymanager.getItem(item).getId() == -1)
            {
                inventorymanager.removeItem(item);
                gameManager.setCursorItem(-1);
                dialogueManager.StartDialogue("Dalv borrat",2);
                
                
            }
        }
    }    
    
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
