using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [SerializeField] private inventorymanager inventorymanager;
    [SerializeField] private dialogueManager dialogueManager;
    [SerializeField] private controllerscreen controllerscreen;
    [SerializeField] private RawImage usar;
    [SerializeField] private RawImage coger;
    [SerializeField] private RawImage mirar;
    [SerializeField] private RawImage cursor;
    [SerializeField] private Camera maincamera;
    private string useButton = "none";
    private int[] flags;
    public string getUseButton()
    {
        return useButton;
    }

    public void UseButtonUsar()
    {
        if (!dialogueManager.getStatus())
        {
            if (useButton == "none")
            {
                usar.GetComponent<Animator>().SetBool("usar_on", true);
                usar.transform.parent.gameObject.GetComponent<Image>().color = new Color(0.07f, 0.07f, 0.07f, 1f);
                useButton = "usar";
                setCursor(1);
            }
            else if (useButton == "usar")
            {
                usar.GetComponent<Animator>().SetBool("usar_on", false);
                usar.transform.parent.gameObject.GetComponent<Image>().color = Color.white;
                useButton = "none";
                setCursor(0);
            }
        }

    }
    public void UseButtonMirar()
    {
        if (!dialogueManager.getStatus())
        {
            if (useButton == "none")
            {

                mirar.GetComponent<Animator>().SetBool("isOn", true);
                mirar.transform.parent.gameObject.GetComponent<Image>().color = new Color(0.07f, 0.07f, 0.07f, 1f);
                useButton = "mirar";
                setCursor(2);
            }
            else if (useButton == "mirar")
            {
                mirar.GetComponent<Animator>().SetBool("isOn", false);
                mirar.transform.parent.gameObject.GetComponent<Image>().color = Color.white;
                useButton = "none";
                setCursor(0);
            }
        }
    }
    public void UseButtonCoger()
    {
        if (!dialogueManager.getStatus())
        {
            if (useButton == "none")
            {
                coger.GetComponent<Animator>().SetBool("isOn", true);
                coger.transform.parent.gameObject.GetComponent<Image>().color = new Color(0.07f, 0.07f, 0.07f, 1f);
                useButton = "coger";
                setCursor(3);
            }
            else if (useButton == "coger")
            {
                coger.GetComponent<Animator>().SetBool("isOn", false);
                coger.transform.parent.gameObject.GetComponent<Image>().color = Color.white;
                useButton = "none";
                setCursor(0);
            }
        }
    }

    public void UseItem(int button)
    {
        if (!dialogueManager.getStatus())
        {
            if (useButton == "none")
            {
                string desc = inventorymanager.getItem(button).getDesc();
                if (desc != null)
                {
                    dialogueManager.StartDialogue(desc, -1);
                }

            }
            else if (useButton == "coger")
            {

                setCursorItem(button);
                inventorymanager.usingItem(button, true);
                useButton = "cogeritem-" + button;
            }
            else if (useButton == ("cogeritem-" + button))
            {
                setCursorItem(-1);
                inventorymanager.usingItem(button, false);
                useButton = "coger";
            }
        }
    }

    public void setCursor(int num)
    {
        if (!dialogueManager.getStatus())
        {
            switch (num)
            {
                case 0:
                    cursor.texture = null;
                    cursor.color = new Color(1f, 1f, 1f, 0f);
                    break;
                case 1:
                    cursor.texture = usar.texture;
                    cursor.color = new Color(1f, 1f, 1f, 1f);
                    break;
                case 2:
                    cursor.texture = mirar.texture;
                    cursor.color = new Color(1f, 1f, 1f, 1f);
                    break;
                case 3:
                    cursor.texture = coger.texture;
                    cursor.color = new Color(1f, 1f, 1f, 1f);
                    break;

            }
        }
    }
    public void setCursorItem(int item)
    {
        if (!dialogueManager.getStatus())
        {
            if (item == -1)
            {
                cursor.transform.parent.GetComponent<RawImage>().texture = null;
                cursor.transform.parent.GetComponent<RawImage>().color = new Color(1f, 1f, 1f, 0f);
                useButton = "coger";
            }
            else
            {
                if (inventorymanager.getItem(item) != null)
                {
                    cursor.transform.parent.GetComponent<RawImage>().texture = inventorymanager.getItem(item).getImage().texture;
                    cursor.transform.parent.GetComponent<RawImage>().color = new Color(1f, 1f, 1f, 1f);
                }

            }
        }
    }
    public void moveScreen(int on)
    {
        Debug.Log("moving");
        //maincamera.GetComponent<Animator>().SetBool("moveOn", true);
        controllerscreen.moveTo(on);
    }
    public int getFlag(int num)
    {
        return flags[num];
    }
    public void settFlag(int num, int valor)
    {
        flags[num]= valor;
    }
    void Start()
    {
        //cofre, panel, libreria, candado estanteria
        flags = new int[4];
    }

    // Update is called once per frame
    void Update()
    {
        cursor.transform.parent.GetComponent<Transform>().position = Mouse.current.position.ReadValue();
    }
}
