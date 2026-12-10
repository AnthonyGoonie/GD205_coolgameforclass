using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.AI;

public class BasicNav : MonoBehaviour
{
    public Transform destination;
    NavMeshAgent basicAgent;



    void Start()
    {
        basicAgent = GetComponent<NavMeshAgent>();
    }

  
    void Update()
    {
        basicAgent.SetDestination(destination.position);
            


    }
}
