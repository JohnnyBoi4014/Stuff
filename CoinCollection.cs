using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoinCollection : MonoBehaviour
{

    public TeleportScript tp;
    public GameManager manager;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            tp.coinCollected = true;
            manager.coins++;
            manager.coinText.text = "Coins: " + manager.coins;
            Destroy(this.gameObject);
        }
    }
}
