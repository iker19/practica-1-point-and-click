using UnityEngine;

public class espacio2 : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private dialogueManager dialogueManager;
    [SerializeField] private inventorymanager inventorymanager;
    [SerializeField] private Sprite[] itemsprites;
    private int libro;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //animator = this.GetComponent<Animator>();
        libro = 0;
    }

    void OnMouseDown()
    {

        if (gameManager.getUseButton() == "usar")
        {

        }


        if (gameManager.getUseButton() == "mirar")
        {
            if (libro != 0)
            {
                dialogueManager.StartDialogue("A ver si con este libro funciona", 0);
            }
            else { dialogueManager.StartDialogue("Parece que falta un libro", 0); }
            ;
        }

        if (gameManager.getUseButton() == "coger")
        {
            switch (libro)
            {
                case (1):

                    inventorymanager.addItem(7);
                    libro = 0;
                    break;
                case (2):
                    gameManager.settFlag(2, gameManager.getFlag(2) - 1);
                    inventorymanager.addItem(8);
                    libro = 0;
                    break;
                case (3):
                    inventorymanager.addItem(9);
                    libro = 0;
                    break;
                case (4):
                    inventorymanager.addItem(10);
                    libro = 0;
                    break;
            }
            this.GetComponent<SpriteRenderer>().sprite = itemsprites[0];
        }

        if (gameManager.getUseButton().Contains("cogeritem"))
        {
            int item = int.Parse(gameManager.getUseButton().Replace("cogeritem-", ""));
            if (libro == 0)
            {
                switch (inventorymanager.getItem(item).getId())
                {
                    case (7):
                        gameManager.setCursorItem(-1);
                        inventorymanager.removeItem(item);
                        libro = 1;
                        this.GetComponent<SpriteRenderer>().sprite = itemsprites[1];
                        //cambiar sprite
                        break;
                    case (8):
                        gameManager.setCursorItem(-1);
                        gameManager.settFlag(2, gameManager.getFlag(2) + 1);
                        inventorymanager.removeItem(item);
                        libro = 2;
                        this.GetComponent<SpriteRenderer>().sprite = itemsprites[2];
                        //cambiar sprite
                        break;
                    case (9):
                        gameManager.setCursorItem(-1);
                        inventorymanager.removeItem(item);
                        libro = 3;
                        this.GetComponent<SpriteRenderer>().sprite = itemsprites[3];
                        //cambiar sprite
                        break;
                    case (10):
                        gameManager.setCursorItem(-1);
                        inventorymanager.removeItem(item);
                        libro = 4;
                        this.GetComponent<SpriteRenderer>().sprite = itemsprites[4];
                        //cambiar sprite
                        break;
                }
            }


        }
    }

    // Update is called once per frame
    void Update()
    {

    }
}
