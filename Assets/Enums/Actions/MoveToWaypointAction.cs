using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Move To Waypoint", story: "Move [NPCController]", category: "Action", id: "ef4f5f6ae9c786ff8a1daf120f312796")]
public partial class MoveToWaypointAction : Action
{
    public BlackboardVariable<NPCController> NPCController;


    protected override Status OnStart()
    {
        // Call the MoveToCurrentWaypoint method on the NPCController instance
        NPCController.Value.MoveToCurrentWaypoint();
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        //if npc has reached the waypoint, return success
        if (NPCController.Value.ReachedWaypoint())
        {
            return Status.Success;
        }
        return Status.Running;
    }

    protected override void OnEnd()
    {
    }
}

