using UnityEngine;
using System.Collections;
using TMPro;
using UnityEngine.InputSystem;
using System.Threading.Tasks;
using UnityEngine.UI;

public class dialogueManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI dialoguebox;
    [SerializeField] private GameObject talkspriteimage;
    public float letterDelay = 0.05f;
    private Coroutine typingCoroutine;
    private InputAction continuar; 
    private bool actiu;

    private void Awake()
        {
            continuar = new InputAction(type: InputActionType.Button, binding: "<Keyboard>/anyKey");
            continuar.AddBinding("<Mouse>/leftButton");
            continuar.AddBinding("<Mouse>/rightButton");
            continuar.AddBinding("<Gamepad>/*button");
            continuar.Enable();
        }

    private void OnDestroy()
        {
            continuar?.Disable();
            continuar?.Dispose();
        }

    public async Task StartDialogue(string dialogue, int talksprite)
        {
            if (!actiu)
            {
                dialoguebox.text = "";
                dialoguebox.transform.parent.GetComponent<Animator>().SetBool("enter", true);
                talkSpritecontroll(talksprite);
                typingCoroutine = StartCoroutine(escribir(dialogue));
                
            }

            
        }
    public IEnumerator escribir(string dialogue)
        {
            Debug.Log("escribin");
            actiu = true;
            yield return new WaitForSeconds(2);

            dialoguebox.text = "<color=white></color>"+dialogue;
            
            for (int i = 1; i<=dialogue.Length; i++){
                
                dialoguebox.text = dialoguebox.text.Replace("</color>","");
                dialoguebox.text = dialoguebox.text.Insert(i+13,"</color>");
                yield return new WaitForSeconds(letterDelay);
            }
            yield return new WaitUntil(() => continuar.triggered);
            dialoguebox.transform.parent.GetComponent<Animator>().SetBool("enter", false);
            yield return new WaitForSeconds(2);
            actiu = false;
            talkSpritecontroll(-1);
        }
    
    public void SkipDialogue()
        {
            if (typingCoroutine != null)
            {
                StopCoroutine(typingCoroutine);
                typingCoroutine = null;
            }
        }
    public void talkSpritecontroll(int animation)
    {
            switch (animation)
                {
                    case -1:
                        talkspriteimage.GetComponent<Animator>().SetBool("neutralOn", false);
                        talkspriteimage.GetComponent<Animator>().SetBool("happyOn", false);
                        talkspriteimage.GetComponent<Animator>().SetBool("sadOn", false);
                    break;
                    case 0:
                        talkspriteimage.GetComponent<Animator>().SetBool("neutralOn", true);
                    break;
                    case 1:
                        talkspriteimage.GetComponent<Animator>().SetBool("happyOn", true);
                    break;
                    case 2:
                        talkspriteimage.GetComponent<Animator>().SetBool("sadOn", true);
                    break;
                }
    }
    public bool getStatus()
    {
        return actiu;
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
