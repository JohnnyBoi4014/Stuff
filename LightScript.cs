using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LightScript : MonoBehaviour
{

    public Animator amine;
    public GameManager manager;

    public bool isLight1;

    public bool activated = false;

    // Start is called before the first frame update
    void Start()
    {
        activated = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (manager.coins > 0 && !activated && isLight1)
        {
            activated = true;
            amine.SetTrigger("madeMistake");
        }
    }
}
