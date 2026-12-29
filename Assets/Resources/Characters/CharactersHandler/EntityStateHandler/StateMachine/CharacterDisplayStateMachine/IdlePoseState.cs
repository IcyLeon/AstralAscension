using CharacterDisplayScreen;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IdlePoseState : PoseState
{
    private float currentTimeInterval;
    private float targetTimeInterval;

    public IdlePoseState(PoseStateMachine CharacterPoseStateMachine) : base(CharacterPoseStateMachine)
    {
        SetRandomTargetInterval();
    }

    public override void Enter()
    {
        base.Enter();
        ResetCurrentTimeInterval();
    }

    public override void Update()
    {
        base.Update();

        if (Time.time - currentTimeInterval > targetTimeInterval)
        {
            TransitToActionState();
            SetRandomTargetInterval();
            ResetCurrentTimeInterval();
        }

    }

    private void ResetCurrentTimeInterval()
    {
        currentTimeInterval = Time.time;
    }

    private void TransitToActionState()
    {
        characterPoseStateMachine.ChangeState(PoseStateMachine.POSE_STATE_ENUM.ACTIONS);
    }

    private void SetRandomTargetInterval()
    {
        targetTimeInterval = Random.Range(5f, 10f);
    }

    public override void Exit()
    {
        base.Exit();
    }
}
