using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KeyScript : MonoBehaviour
{

    public TeleportScript tp;
    
    // Start is called before the first frame update
    void Start()
    {
        tp.coinCollected = false;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            other.GetComponent<InventoryScript>().slot1.texture = other.GetComponent<InventoryScript>().keyIMG.texture;
            tp.coinCollected = true;
            Destroy(this.gameObject);
        }
    }
}
