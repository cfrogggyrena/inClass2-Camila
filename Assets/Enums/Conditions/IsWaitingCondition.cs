using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "IsWaitingCondition", story: "the condition for waiting time to activate", category: "Conditions", id: "4c73c81ab3c63336f28c4dfd7d80578f")]
public partial class IsWaitingCondition : Condition
{

    public BlackboardVariable<bool> IsWaiting;

    public override bool IsTrue()
    {
        // return the value of the IsWaiting blackboard variable
        return IsWaiting.Value;
    }

    public override void OnStart()
    {
        BehaviorGraphAgent behaviorGraphAgent = GameObject.GetComponent<BehaviorGraphAgent>();
        if (behaviorGraphAgent == null ||
            !behaviorGraphAgent.BlackboardReference.GetVariable("IsWaiting", out IsWaiting))
        {
            throw new InvalidOperationException(
                "IsWaitingCondition requires an IsWaiting blackboard variable.");
        }
    }

    public override void OnEnd()
    {
    }
}
