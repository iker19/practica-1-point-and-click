using UnityEngine;

public class controllerscreen : MonoBehaviour
{
    [SerializeField] private GameObject posScreen1;
    [SerializeField] private GameObject posScreen2;
    [SerializeField] private GameObject posScreen3;
    [SerializeField] private GameObject posScreen4;
    private bool actiu;
    private int possActual;
    private int moveToPoss;
    public  Vector3 velocity = new Vector3(0,0,2);
    public  Vector3 diff;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void moveTo(int on)
    {
        if (!actiu)
        {
            transform.GetChild(0).GetChild(0).GetComponent<Animator>().SetBool("moveOn",true);
            if ((moveToPoss+on)>4)
                {
                    moveToPoss = 1;
                }
                else if ((moveToPoss+on)<1)
                {
                    moveToPoss = 4;
                }
                else
                {
                    moveToPoss = moveToPoss+on;
                }
                actiu = true;
                
        }
        
    }
    
    void Start()
    {
        possActual = 1;
        moveToPoss = 1;
        actiu = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (moveToPoss!=possActual)
        {
            
            switch (moveToPoss)
            {
                case 1:

                    this.transform.position = Vector3.Lerp(this.transform.position, posScreen1.transform.position, Time.deltaTime);
                    diff = transform.position-posScreen1.transform.position;
                    if (diff.sqrMagnitude < 50f)
                    {
                        transform.position=posScreen1.transform.position;
                        possActual=1;
                        actiu = false;
                        transform.GetChild(0).GetChild(0).GetComponent<Animator>().SetBool("moveOn",false);

                    }
                break;
                
                case 2:

                    this.transform.position = Vector3.Lerp(this.transform.position, posScreen2.transform.position, Time.deltaTime);
                    diff = transform.position-posScreen2.transform.position;
                    if (diff.sqrMagnitude < 50f)
                    {
                        transform.position=posScreen2.transform.position;
                        possActual=2;
                        actiu = false;
                        transform.GetChild(0).GetChild(0).GetComponent<Animator>().SetBool("moveOn",false);
                    }
                break;
                
                case 3:
                    this.transform.position = Vector3.Lerp(this.transform.position, posScreen3.transform.position, Time.deltaTime);
                    diff = transform.position-posScreen3.transform.position;
                    if (diff.sqrMagnitude < 50f)
                    {
                        transform.position=posScreen3.transform.position;
                        possActual=3;
                        actiu = false;
                        transform.GetChild(0).GetChild(0).GetComponent<Animator>().SetBool("moveOn",false);
                    }
                break;
                
                case 4:
                    this.transform.position = Vector3.Lerp(this.transform.position, posScreen4.transform.position, Time.deltaTime);
                    diff = transform.position-posScreen4.transform.position;
                    if (diff.sqrMagnitude < 50f)
                    {
                        transform.position=posScreen4.transform.position;
                        possActual=4;
                        actiu = false;
                        transform.GetChild(0).GetChild(0).GetComponent<Animator>().SetBool("moveOn",false);
                    }
                break;
            }
            
        }
    }
}
