using UnityEngine;

public class WanderBehaviour : MonoBehaviour
{
    public float maxSpeed = 3f;

    public float wanderRadius = 4f;
    public float wanderDistance = 3f;
    public float wanderJitter = 1f;

    private Vector3 velocity;
    private Vector3 wanderTarget;

    void Start()
    {
        wanderTarget = transform.forward * wanderDistance;
    }

    void Update()
    {
        wanderTarget += new Vector3(
            Random.Range(-1f, 1f) * wanderJitter,
            0,
            Random.Range(-1f, 1f) * wanderJitter);

        wanderTarget =
            wanderTarget.normalized * wanderRadius;

        Vector3 targetLocal =
            wanderTarget +
            transform.forward * wanderDistance;

        Vector3 worldTarget =
            transform.TransformPoint(targetLocal);

        Vector3 desiredVelocity =
            (worldTarget - transform.position).normalized
            * maxSpeed;

        Vector3 steeringForce =
            desiredVelocity - velocity;

        velocity += steeringForce * Time.deltaTime;

        transform.position += velocity * Time.deltaTime;

        if (velocity.magnitude > 0.1f)
        {
            transform.forward = velocity.normalized;
        }
    }
}