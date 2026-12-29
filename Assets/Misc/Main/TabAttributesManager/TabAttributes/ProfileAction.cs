using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static CharacterDisplayScreen.PoseStateMachine;

public class ProfileAction : CharacterTabAttributeAction
{
    protected override POSE_STATE_ENUM GetPoseState()
    {
        return POSE_STATE_ENUM.PROFILE;
    }
}
