using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TeleportScript : MonoBehaviour
{

    //public bool shouldTeleport;

    public GameObject location;

    public bool coinCollected;
    // Start is called before the first frame update
    void Start()
    {
        //shouldTeleport = true;
        coinCollected = false;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player" && coinCollected)
        {
            //shouldTeleport = false;
            other.gameObject.transform.position = (location.transform.position);
            other.GetComponent<InventoryScript>().slot1.texture = null;
        }
    }
}
