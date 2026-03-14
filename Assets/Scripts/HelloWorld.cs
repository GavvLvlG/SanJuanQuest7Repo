using UnityEngine;

public class HelloWorld : MonoBehaviour
{
    public bool isON = false;
    public int num1 = 0;
    private int num2 = 6;
    private float num3 = 1.0f;
    public string text1 = "I'll kill you";
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Command(text1);
    }

    void Command(string cmd)
    {
        Debug.Log(cmd);
    }
}
