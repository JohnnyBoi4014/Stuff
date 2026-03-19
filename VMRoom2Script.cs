using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VMRoom2Script : MonoBehaviour
{
    
    public GameManager manager;

    public bool lightsOn = false;

    public Light topLight;

    public GameObject topLightOnOff;
    
    // Start is called before the first frame update
    void Start()
    {
        topLightOnOff.SetActive(false);
        lightsOn = false;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            if (manager.coins >= 100 && !lightsOn)
            {
                manager.coins = manager.coins - 100;
                manager.coinText.text = "Coins: " + manager.coins;

                lightsOn = true;
                topLightOnOff.SetActive(true);

                topLight.intensity = 0.1f;

                if (manager.coins >= 1)
                {
                    int b = manager.coins;
                    
                    establishLights(b);
                }
                
                /*if (manager.coins >= 50)
                {
                    manager.coins = manager.coins - 50;
                    manager.coinText.text = "Coins: " + manager.coins;

                    topLight.intensity += 0.1f;
                }
                
                if (manager.coins >= 50)
                {
                    manager.coins = manager.coins - 50;
                    manager.coinText.text = "Coins: " + manager.coins;

                    topLight.intensity += 0.1f;
                }

                if (manager.coins >= 50)
                {
                    manager.coins = manager.coins - 50;
                    manager.coinText.text = "Coins: " + manager.coins;

                    topLight.intensity += 0.1f;
                }

                if (manager.coins >= 50)
                {
                    manager.coins = manager.coins - 50;
                    manager.coinText.text = "Coins: " + manager.coins;

                    topLight.intensity += 0.1f;
                }*/
            }
        }
    }

    private void establishLights(int coin)
    {
        float a = 0.002f * coin;
        topLight.intensity += a;
        manager.coins = manager.coins - coin;
        manager.coinText.text = "Coins: " + manager.coins;
    }
}
