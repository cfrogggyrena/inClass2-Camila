using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Advance Waypoint", story: "advances to the waypoint", category: "Action", id: "f8f8b07404744475d420751af4d993dc")]
public partial class AdvanceWaypointAction : Action
{

    public BlackboardVariable<NPCController> NPCController;
    protected override Status OnStart()
    {
        NPCController.Value.AdvanceWaypoint();

        return Status.Success;
    }

    // protected override Status OnUpdate()
    // {
    //     return Status.Success;
    // }

    // protected override void OnEnd()
    // {
    // }
}

