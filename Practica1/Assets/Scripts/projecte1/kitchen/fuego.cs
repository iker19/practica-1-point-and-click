using UnityEngine;

public class fuego : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private dialogueManager dialogueManager;
    [SerializeField] private inventorymanager inventorymanager;
    private bool encendido;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private Animator animator;
    void Start()
    {
        encendido = false;
        animator = this.GetComponent<Animator>();
    }

    void OnMouseDown()
    {

        if (gameManager.getUseButton() == "usar")
        {
            if (!encendido)
            {
                encendido = true;
                animator.SetBool("isOn", true);
            }
            else
            {
                encendido = false;
                animator.SetBool("isOn", false);
            }

        }


        if (gameManager.getUseButton() == "mirar")
        {
            if (!encendido)
            {
                dialogueManager.StartDialogue("Unos fogones, creo ue puedo encenderlos", 0);
            }
            else { dialogueManager.StartDialogue("Se ve vestante caliente, seguro pudedo calentar algo con esto", 0); }
        }

        if (gameManager.getUseButton() == "coger")
        {

        }

        if (gameManager.getUseButton().Contains("cogeritem"))
        {
            int item = int.Parse(gameManager.getUseButton().Replace("cogeritem-", ""));
            if ((inventorymanager.getItem(item).getId() == 11) && (encendido))
            {
                gameManager.setCursorItem(-1);
                dialogueManager.StartDialogue("'El trozo de hielo se derite, dentro hay un libro'", -1);
                inventorymanager.removeItem(item);

                inventorymanager.addItem(8);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {

    }
}
