using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerElementalBurstUnleashedState : PlayerElementalBurstState
{
    public ElementalBurstStateMachine elementalBurst { get; }

    public PlayerElementalBurstUnleashedState(ElementalBurstStateMachine Skill) : base(Skill)
    {
        elementalBurst = Skill;
    }

    public override void OnAnimationTransition()
    {
        base.OnAnimationTransition();

        TransitBurstState();
    }

    protected virtual void TransitBurstState()
    {
        playableCharacterStateMachine.ChangeState(playableCharacterStateMachine.playerIdleState);
    }
}