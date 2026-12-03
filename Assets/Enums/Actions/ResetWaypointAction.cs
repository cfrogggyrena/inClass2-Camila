using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Reset Waypoint", story: "resets the waypoint back", category: "Action", id: "8d5f2e6cdc7d97b272e51b249f087c0d")]
public partial class ResetWaypointAction : Action
{

    public BlackboardVariable<NPCController> NPCController;
    protected override Status OnStart()
    {
        // Call the ResetWaypoint method on the NPCController instance
        NPCController.Value.ResetWaypoint();
        return Status.Success;
    }

    // protected override Status OnUpdate()
    // {
        
    // }

    // protected override void OnEnd()
    // {
    // }
}

