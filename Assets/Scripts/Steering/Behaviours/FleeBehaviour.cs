using UnityEngine;

public class FleeBehaviour : SteeringBehaviourBase
{

    public Transform enemyTarget;
    public float fleeDistance = 5.0f;
    public bool shouldReachGoal = false;


    private Vector3 desiredVelocity;
    private bool showGizmoArrows = true;


    public override Vector3 CalculateForce()
    {

        if (enemyTarget != null)
        {
            target = enemyTarget.position;
        }
        else
        {
            CheckMouseInput();
        }

        float distance = (transform.position - target).magnitude;
        if (distance > fleeDistance)
        {
            steeringAgent.reachedGoal = shouldReachGoal;
            showGizmoArrows = false;
            return Vector3.zero;
        }

        steeringAgent.reachedGoal = false;

        showGizmoArrows = true;
        steeringAgent.reachedGoal = false;

        desiredVelocity = (transform.position - target).normalized;
        desiredVelocity *= steeringAgent.maxSpeed;

        return (desiredVelocity - steeringAgent.velocity);
    }

    protected virtual void OnDrawGizmos()
    {
        if (showGizmoArrows == false)
        {
            return;
        }

        if (steeringAgent != null)
        {
            DebugExtension.DebugArrow(transform.position, desiredVelocity, Color.red);
            DebugExtension.DebugArrow(transform.position, steeringAgent.velocity, Color.blue);
        }

        DebugExtension.DrawCircle(target, Vector3.up, Color.green, fleeDistance);
    }
}