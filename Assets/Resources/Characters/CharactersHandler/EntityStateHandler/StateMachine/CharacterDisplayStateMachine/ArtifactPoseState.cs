using CharacterDisplayScreen;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArtifactPoseState : PoseState
{
    public ArtifactPoseState(PoseStateMachine CharacterPoseStateMachine) : base(CharacterPoseStateMachine)
    {
    }

    public override void Enter()
    {
        base.Enter();
        StartAnimation("isPraying");
    }

    public override void Exit()
    {
        base.Exit();
        StopAnimation("isPraying");
    }
}
