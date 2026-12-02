using UnityEngine;
using UnityEngine.AI;

public class PatrolNPC : MonoBehaviour
{
    public Transform[] waypoints;

    private NavMeshAgent agent;
    private int currentWaypoint = 0;

    //animation stuff
    private Animator animator;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>(); //get animator

        if (waypoints.Length > 0)
        {
            agent.SetDestination(waypoints[currentWaypoint].position);
        }
    }

    void Update()
    {
        // if (waypoints.Length == 0)
        //     return;
        float speed = agent.velocity.magnitude;
        animator.SetFloat("Speed", speed); //set the speed parameter in the animator

        if (!agent.pathPending &&
            agent.remainingDistance <= agent.stoppingDistance)
        {
            currentWaypoint++;

            if (currentWaypoint >= waypoints.Length)
            {
                currentWaypoint = 0;
            }

            agent.SetDestination(
                waypoints[currentWaypoint].position
            );
        }
    }
}