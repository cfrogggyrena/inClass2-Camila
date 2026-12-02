using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

[RequireComponent(typeof(NavMeshAgent), typeof(Animator))]
public class NPCNavMeshController : MonoBehaviour
{
    private NavMeshAgent agent;
    private Animator animator;

    [SerializeField]
    private float angularDampeningTime = 5.0f; // Time to smooth the rotation
    private float deadZone = 10.0f; // Dead zone for rotation in degrees

    private float speed = 0.0f;
    private readonly int SpeedHashCode = Animator.StringToHash("Speed");

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        // get a ray from the point on screen into the world using the camera
        Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
        RaycastHit hit;

        //raycast to find a point on the nav mesh to talk to
        if (Physics.Raycast(ray, out hit, 100))
        {
            // Check if the hit point is on the NavMesh
            agent.SetDestination(hit.point);
        }



        //
        if (agent.desiredVelocity != Vector3.zero)
        {
            // Calculate sppeed
            speed  = Vector3.Project(agent.desiredVelocity, transform.forward).magnitude * agent.speed;

            //find angle
            float angle = Vector3.Angle(transform.forward, agent.desiredVelocity);
            if (Mathf.Abs(angle) <= deadZone)
            {
                transform.LookAt(transform.position + agent.desiredVelocity);
            }
            else
            {
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(agent.desiredVelocity), angularDampeningTime * Time.deltaTime);
            }
        }
        else
        {
            speed = 0.0f;
        }
        animator.SetFloat(SpeedHashCode, speed);
        return;
    }

    private void OnAnimatorMove()
    {
        // apply the root motion to the NavMeshAgent
        agent.velocity = animator.deltaPosition / Time.deltaTime;
    }
}