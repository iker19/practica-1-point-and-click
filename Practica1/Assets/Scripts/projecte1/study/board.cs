using UnityEngine;

public class board : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private dialogueManager dialogueManager;
    [SerializeField] private inventorymanager inventorymanager;
    private Animator animator;

    void Start()
    {
    }

    void OnMouseDown()
    {
        
        if(gameManager.getUseButton()=="usar")
        {
            if (gameManager.getFlag(1)==1)
            {
                dialogueManager.StartDialogue("'Al tocar-lo un poco notas que se puede mover, decides apartar-lo para ver que hay detrás, encuentras una llave'",-1);
                gameManager.settFlag(1,2);
                inventorymanager.addItem(3);
            }

        }


        if(gameManager.getUseButton()=="mirar")
        {
            if (gameManager.getFlag(1)==1)
            {
                dialogueManager.StartDialogue("Haora que veo, creo que tiene algo detras",0);
            }
            else{
                dialogueManager.StartDialogue("Parecen ser notas sobre las salas, creo que es un mapa",0);
            }
            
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
