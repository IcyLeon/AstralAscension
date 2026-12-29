using CharacterDisplayScreen;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActionPoseState : PoseState
{
    public ActionPoseState(PoseStateMachine CharacterPoseStateMachine) : base(CharacterPoseStateMachine)
    {
    }

    public override void Enter()
    {
        base.Enter();
        characterPoseStateMachine.SetAnimationTrigger("Action1");
    }

    public override void Update()
    {
        base.Update();

        if (characterPoseStateMachine.IsTag("IdleAction") && characterPoseStateMachine.GetNormalizedTime() >= 0.95f)
        {
            Debug.Log("Transit to Idle");
            TransitToIdleState();
        }
    }

    private void TransitToIdleState()
    {
        characterPoseStateMachine.ChangeState(PoseStateMachine.POSE_STATE_ENUM.IDLE);
    }

    public override void Exit()
    {
        base.Exit();
    }
}
