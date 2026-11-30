using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "ToggleLightState", story: "toggle light on or off", category: "Action", id: "9b2281cead7d0869b4d5db81af9ccd77")]
public partial class ToggleLightStateAction : Action
{
    BehaviorGraphAgent behaviorGraphAgent;

    BlackboardVariable<Light> light;
    BlackboardVariable<LightEnumStates> state;
    protected override Status OnStart()
    {
        behaviorGraphAgent = GameObject.GetComponent<BehaviorGraphAgent>();
        behaviorGraphAgent.BlackboardReference.GetVariable<Light>("Light", out light);

        behaviorGraphAgent.BlackboardReference.GetVariable<LightEnumStates>("State", out state);



        return Status.Running;  
    }

    protected override Status OnUpdate()
    {
        light.Value.enabled = !light.Value.enabled; //toggle the light state
        state.Value = LightEnumStates.Wait; //set the state to wait after toggling
        
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

