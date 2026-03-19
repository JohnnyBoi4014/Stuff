using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VendingMachine : MonoBehaviour
{
    
    public GameManager manager;

    public WallScript wall;

    public bool shouldSpend = true;
    
    // Start is called before the first frame update
    void Start()
    {
        shouldSpend = true;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            if (manager.coins > 0 && shouldSpend)
            {
                shouldSpend = false;
                
                manager.coins--;
                manager.coinText.text = "Coins: " + manager.coins;
                wall.shouldMove = true;
            }
        }
    }
}
