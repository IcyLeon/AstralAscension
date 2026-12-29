using CharacterDisplayScreen;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static CharacterDisplayScreen.PoseStateMachine;

public static class PoseMiscEvents
{
    public static event Action<POSE_STATE_ENUM> OnPoseChanged;

    public static void ChangeState(POSE_STATE_ENUM PoseState)
    {
        OnPoseChanged?.Invoke(PoseState);
    }
}