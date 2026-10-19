using UnityEngine;
using UnityEngine.SceneManagement;

public class end : MonoBehaviour
{
    public void start()
    {
        Debug.Log("start");
        SceneManager.LoadScene("pantallatest");
    }
    public void endreal()
    {
        Application.Quit();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
