using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlatformCode : MonoBehaviour
{
    
    public int platNum = 0;

    public Animator amine;

    // Start is called before the first frame update
    void Start()
    {
        amine.SetInteger("platNum", platNum);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
