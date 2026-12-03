using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Idle Action", story: "stays idle", category: "Action", id: "6a7243dee84626ef02d842c25398297f")]
public partial class IdleAction : Action
{
    public BlackboardVariable<float> IdleTime;

    float timer;

    protected override Status OnStart()
    {
        timer = IdleTime.Value; // set the timer to the specified idle time
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        timer -= Time.deltaTime; // decrement the timer by the time elapsed since the last frame
        if (timer <= 0f)
        {
            return Status.Success; // if the timer has run out, return success
        }
        return Status.Running; // otherwise, keep running
    }

    protected override void OnEnd()
    {
    }
}

