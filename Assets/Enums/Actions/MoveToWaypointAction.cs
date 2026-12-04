using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using System.Collections.Generic;


[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Move To Waypoint Action", story: "moves to a specific waypoint", category: "Action", id: "0d5d4ab08f2dd51611dea4d2ad670e47")]
public partial class MoveToWaypointAction : Action
{
    BehaviorGraphAgent behaviorGraphAgent;


    //blackboard variables
    BlackboardVariable<NPCController> npcController;
    BlackboardVariable<System.Collections.Generic.List<GameObject>> waypoints;
    BlackboardVariable<int> currentWaypoint;
    BlackboardVariable<bool> isWaiting;

    protected override Status OnStart()
    {
        //get the behavior graph agent
        behaviorGraphAgent =
        GameObject.GetComponent<BehaviorGraphAgent>();

        bool npcFound =
            behaviorGraphAgent.BlackboardReference
            .GetVariable("NPCController", out npcController);

        bool waypointFound =
            behaviorGraphAgent.BlackboardReference
            .GetVariable("Waypoints", out waypoints);

        //debugging to check if waypoints are even found
        Debug.Log($"Waypoint Count = {waypoints.Value.Count}");

        bool currentFound =
            behaviorGraphAgent.BlackboardReference
            .GetVariable("CurrentWaypoint", out currentWaypoint);

        bool waitingFound =
            behaviorGraphAgent.BlackboardReference
            .GetVariable("IsWaiting", out isWaiting);

        //Debugging bc im stuck lmao...prayge
        Debug.Log($"NPC Found: {npcFound}");
        Debug.Log($"Waypoint Found: {waypointFound}");
        Debug.Log($"Current Found: {currentFound}");
        Debug.Log($"Waiting Found: {waitingFound}");

        // set the destination of the NPC to the current waypoint (oops almost forgot to do this)
        npcController.Value.Agent.SetDestination(waypoints.Value[currentWaypoint.Value].transform.position);

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (npcController.Value.Agent.pathPending)
            return Status.Running;

        if (npcController.Value.Agent.remainingDistance <=
            npcController.Value.Agent.stoppingDistance + 0.2f)
        {
            if (currentWaypoint.Value == waypoints.Value.Count - 1)
            {
                isWaiting.Value = true;
                return Status.Success;
            }

            currentWaypoint.Value++;

            npcController.Value.Agent.SetDestination(waypoints.Value[currentWaypoint.Value].transform.position);
        }

        return Status.Running;
    }

    protected override void OnEnd()
    {
    }
}

