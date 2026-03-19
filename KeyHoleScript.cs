using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;


[RequireComponent(typeof(NavMeshAgent))]

public class KeyHoleScript : MonoBehaviour
{

    public GameObject player;

    NavMeshAgent agent;

    public RawImage keyIMG;

    public DoorScript ds;

    // Start is called before the first frame update
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    // Update is called once per frame
    void Update()
    {
        agent.SetDestination(player.transform.position);

        if (agent.remainingDistance < 2 && player.GetComponent<InventoryScript>().slot1.texture == keyIMG.texture)
        {
            if (Input.GetKey(KeyCode.K))
            {
                ds.canOpen = true;
                player.GetComponent<InventoryScript>().slot1.texture = null;
            }
        }
    }
}
