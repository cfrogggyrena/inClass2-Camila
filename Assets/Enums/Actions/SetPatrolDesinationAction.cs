using System;
using System.Collections.Generic;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Set Patrol Desination", story: "sets the destination of the patrol pattern", category: "Action", id: "78fd080b10eebeba908cb473c0be09ee")]
public partial class SetPatrolDesinationAction : Action
{
    BehaviorGraphAgent behaviorGraphAgent;

    // blackboard variables
    BlackboardVariable<NPCController> npcController;
    BlackboardVariable<List<GameObject>> waypoints;
    BlackboardVariable<int> currentWaypoint;

    protected override Status OnStart()
    {
        behaviorGraphAgent = GameObject.GetComponent<BehaviorGraphAgent>();

        behaviorGraphAgent.BlackboardReference.GetVariable("NPCController", out npcController);

        behaviorGraphAgent.BlackboardReference.GetVariable("Waypoints", out waypoints);

        behaviorGraphAgent.BlackboardReference
            .GetVariable("CurrentWaypoint", out currentWaypoint);
        //debugging to check if waypoints are even found
        //Debug.Log($"Waypoint Count = {waypoints.Value.Count}");

        if (waypoints.Value.Count == 0)
            return Status.Running;

        npcController.Value.Agent.SetDestination(waypoints.Value[currentWaypoint.Value].transform.position);

        return Status.Success;
    }

    protected override Status OnUpdate()
    {
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

