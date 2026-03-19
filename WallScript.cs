using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WallScript : MonoBehaviour
{

    public bool shouldMove = false;

    public Animator amine;

    // Start is called before the first frame update
    void Start()
    {
        shouldMove = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (shouldMove)
        {
            shouldMove = false;
            amine.SetTrigger("ShouldMove");
        }
    }
}
