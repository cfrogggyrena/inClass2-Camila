using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Wait At Last Waypoint", story: "waits at the last waitpoint for defined time", category: "Action", id: "b5a6f83ab7a97b8cfe9cddb561016d07")]
public partial class WaitAtLastWaypointAction : Action
{

    BehaviorGraphAgent behaviorGraphAgent;


    // blackboard variables
    BlackboardVariable<float> waitTime;
    BlackboardVariable<float> waitTimer;

    BlackboardVariable<bool> isWaiting;

    BlackboardVariable<int> currentWaypoint;
    BlackboardVariable<NPCController> npcControllerVariable;


    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    private NPCController npcController;
    private float patrolSpeed;

    protected override Status OnStart()
    {
        behaviorGraphAgent = GameObject.GetComponent<BehaviorGraphAgent>();

        behaviorGraphAgent.BlackboardReference.GetVariable("WaitTime", out waitTime);

        behaviorGraphAgent.BlackboardReference.GetVariable("WaitTimer", out waitTimer);

        behaviorGraphAgent.BlackboardReference.GetVariable("IsWaiting", out isWaiting);

        behaviorGraphAgent.BlackboardReference.GetVariable("CurrentWaypoint", out currentWaypoint);

        if (!behaviorGraphAgent.BlackboardReference.GetVariable(
                "NPCController", out npcControllerVariable) ||
            npcControllerVariable.Value == null)
        {
            LogFailure("Missing NPCController blackboard variable.");
            return Status.Failure;
        }

        npcController = npcControllerVariable.Value;
        patrolSpeed = npcController.Agent.speed;
        npcController.Agent.speed = 0f;
        npcController.Animator.SetFloat(SpeedHash, 0f);

        if (waitTimer.Value <= 0f)
            waitTimer.Value = waitTime.Value;

        Debug.Log("Starting wait time");
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        waitTimer.Value -= Time.deltaTime;

        if (waitTimer.Value <= 0f)
        {
            currentWaypoint.Value = 0;
            isWaiting.Value = false;

            waitTimer.Value = waitTime.Value;
            Debug.Log("Wait time completed, moving to next waypoint"); 
            return Status.Success;
        }

        return Status.Running;
    }

    protected override void OnEnd()
    {
        if (npcController != null)
            npcController.Agent.speed = patrolSpeed;
    }
}

