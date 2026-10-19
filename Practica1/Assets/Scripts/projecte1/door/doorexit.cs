using UnityEngine;
using UnityEngine.SceneManagement;

public class doorexit : MonoBehaviour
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
            dialogueManager.StartDialogue("Si encuentro la llave podre escapar",0);
        }

        if(gameManager.getUseButton()=="coger")
        {

        }

        if(gameManager.getUseButton().Contains("cogeritem"))
        {
            int item = int.Parse(gameManager.getUseButton().Replace("cogeritem-",""));
            if (inventorymanager.getItem(item).getId() == 6)
            {
                Debug.Log("end");
                SceneManager.LoadScene("theend");
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
