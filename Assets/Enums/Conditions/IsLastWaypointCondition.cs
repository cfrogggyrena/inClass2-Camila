using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "Is Last Waypoint", story: "with the condition is the last waypoint", category: "Conditions", id: "932ad38358d76ea4f0576802a7a3ebba")]
public partial class IsLastWaypointCondition : Condition
{

    public BlackboardVariable<NPCController> NPCController;
    public override bool IsTrue()
    {
        return NPCController.Value.IsLastWaypoint() && NPCController.Value.ReachedWaypoint();
    }

    public override void OnStart()
    {
    }

    public override void OnEnd()
    {
    }
}
