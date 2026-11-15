using UnityEngine;

public class WanderBehaviour : SeekBehaviour
{

    public float wanderDistance = 2.0f;
    public float wanderRadius = 1.0f;
    public float wanderJitter = 20.0f;

    private Vector3 wanderTarget;


    void Start()
    {
        //create random positions around the origin
       float theta = Random.Range(0, Mathf.PI * 2);
        wanderTarget = new Vector3(wanderRadius * Mathf.Cos(theta), 0.0f, wanderRadius * Mathf.Sin(theta));
    }

    public override Vector3 CalculateForce()
    {
    
        //move the point within a small box 
        float wanderJitterTimeSlice = wanderJitter * Time.deltaTime;
        wanderTarget = new Vector3(Random.Range(-1.0f, 1.0f) * wanderJitterTimeSlice, 0.0f, Random.Range(-1.0f, 1.0f) * wanderJitterTimeSlice);

        //normalize the point and put it back on the circle
        wanderTarget.Normalize();
        wanderTarget *= wanderRadius;

        //move the point in local space out by the wander distance
        target = wanderTarget + new Vector3(0, 0, wanderDistance);

        //move the target to world space in relation to the agent
        target = steeringAgent.transform.rotation * target + steeringAgent.transform.position;
        
        return base.CalculateForce();
    }

    protected override void OnDrawGizmos()
    {
        Vector3 circle = transform.rotation * new Vector3(0, 0, wanderDistance) + transform.position;
        DebugExtension.DrawCircle(circle, Vector3.up, Color.red, wanderRadius);

        Debug.DrawLine(transform.position, circle, Color.yellow);
        Debug.DrawLine(transform.position, target, Color.blue);
    }
}