using UnityEngine;


public class SeekBehaviour : SteeringBehaviourBase
{
    //public Transform target;

    //public float maxSpeed = 5f;

    //private Vector3 velocity;

    //void Update()
    //{
    //    Vector3 desiredVelocity =
    //        (target.position - transform.position).normalized
    //        * maxSpeed;

    //    Vector3 steeringForce =
    //        desiredVelocity - velocity;

    //    velocity += steeringForce * Time.deltaTime;

    //    transform.position += velocity * Time.deltaTime;

    //    if (velocity.magnitude > 0.1f)
    //    {
    //        transform.forward = velocity.normalized;
    //    }
    //}


    protected Vector3 desiredVelocity;

    public override Vector3 CalculateForce()
    {


        CheckMouseInput();

        desiredVelocity = (target - transform.position).normalized; 

        desiredVelocity = desiredVelocity * steeringAgent.maxSpeed;

        return (desiredVelocity - steeringAgent.velocity);
    }

    protected virtual void OnDrawGizmos()
    {
        if (steeringAgent != null)
        {
            DebugExtension.DebugArrow(transform.position, desiredVelocity, Color.red);
            DebugExtension.DebugArrow(transform.position, steeringAgent.velocity, Color.blue);
        }

        DebugExtension.DebugPoint(target, Color.magenta);
    }
}