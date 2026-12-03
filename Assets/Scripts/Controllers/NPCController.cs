using UnityEngine;
using UnityEngine.AI;

public class NPCController : MonoBehaviour
{
    [Header("Patrol")]
    public Transform[] waypoints;

    [HideInInspector]
    public int currentWaypoint;

    private NavMeshAgent agent;
    private Animator animator;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();

        agent.updatePosition = false;
    }

    void Update()
    {
        animator.SetFloat(
            "Speed",
            agent.velocity.magnitude
        );
    }

    void OnAnimatorMove()
    {
        transform.position =
            animator.rootPosition;

        agent.nextPosition =
            transform.position;
    }

    public void MoveToCurrentWaypoint()
    {
        if (waypoints.Length == 0)
            return;

        agent.SetDestination(
            waypoints[currentWaypoint].position
        );
    }

    public bool ReachedWaypoint()
    {
        if (agent.pathPending)
            return false;

        return agent.remainingDistance <=
               agent.stoppingDistance;
    }

    public bool IsLastWaypoint()
    {
        return currentWaypoint ==
               waypoints.Length - 1;
    }

    public void AdvanceWaypoint()
    {
        currentWaypoint++;

        if (currentWaypoint >= waypoints.Length)
            currentWaypoint = 0;
    }

    public void ResetWaypoint()
    {
        currentWaypoint = 0;
    }
}