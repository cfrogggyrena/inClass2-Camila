using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using Unity.VisualScripting;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "LightWaitState", 
story: "will wait for N seconds then toggle the light", 
category: "Action", id: "460e38fa58f9c36217e30555c1921e3e")]
public partial class LightWaitStateAction : Action
{
    BehaviorGraphAgent behaviorGraphAgent;

    BlackboardVariable<float> waitTime;

    BlackboardVariable<LightEnumStates> state;


    float currentTime = 0.0f;


    // Start is called before the first frame update
    protected override Status OnStart()
    {
        behaviorGraphAgent = GameObject.GetComponent<BehaviorGraphAgent>();
        behaviorGraphAgent.BlackboardReference.GetVariable<LightEnumStates>("LightState", out state);
        behaviorGraphAgent.BlackboardReference.GetVariable<float>("WaitTime", out waitTime);
        if(currentTime <= 0.0f)
        {
            //set the time
            currentTime = waitTime.Value; //value gets extracted 
        }
        return Status.Running;
    }


    // Update is called once per frame
    protected override Status OnUpdate()
    {
        currentTime -= Time.deltaTime; //decreasing over time

        if(currentTime <= 0.0f)
        {
            //toggle the light
            state.Value = LightEnumStates.Toggle;
        }
        else
        {
            state.Value = LightEnumStates.Wait;
        }

        return Status.Success;
    }

    // End is called when the action is stopped
    protected override void OnEnd()
    {
    }
}

