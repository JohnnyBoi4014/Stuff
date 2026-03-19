using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class NumberPadScript : MonoBehaviour
{

    NavMeshAgent agent;
    public Transform target;

    public PauseScript keypad;

    // Start is called before the first frame update
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    // Update is called once per frame
    void Update()
    {

        agent.SetDestination(target.position);

        if (agent.remainingDistance < 2 && Input.GetKey(KeyCode.P))
        {
            keypad.Pause();
        }
    }
}
