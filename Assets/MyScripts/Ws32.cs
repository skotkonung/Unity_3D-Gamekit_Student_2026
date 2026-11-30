using UnityEngine;

public class Ws32 : MonoBehaviour
{
    public GameObject ws3;
    public string message;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ws3.GetComponent<Ws3>().PrintDebugMessage(message);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
