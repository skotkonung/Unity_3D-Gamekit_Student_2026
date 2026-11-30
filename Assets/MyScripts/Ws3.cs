using UnityEngine;

public class Ws3 : MonoBehaviour
{
    public int playerHP = 1;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerHP = 100;
    }

    // Update is called once per frame
    void Update()
    {
        DamagePlayer(10);
    }

    void DamagePlayer(int dmg)
    {
        playerHP -= dmg;
    }
    
    public void PrintDebugMessage(string message)
    {
        Debug.Log(message + " from " + gameObject.name);
    }
}
