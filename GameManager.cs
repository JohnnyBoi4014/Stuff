using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    // Start is called before the first frame update

    public int coins = 0;

    public TextMeshProUGUI coinText;
    
    void Start()
    {
        coins = 0;
        coinText.text = "Coins: 0";
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
