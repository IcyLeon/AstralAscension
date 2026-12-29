using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace CharacterDisplayScreen
{
    public abstract class PoseState : IState
    {
        protected PoseStateMachine characterPoseStateMachine;
        public PoseState(PoseStateMachine CharacterPoseStateMachine)
        {
            characterPoseStateMachine = CharacterPoseStateMachine;
        }

        public virtual void Enter()
        {
            OnEnable();
        }

        public virtual void Exit()
        {
            OnDisable();
        }

        public virtual void FixedUpdate()
        {

        }

        public virtual void LateUpdate()
        {

        }

        public void OnAnimationTransition()
        {

        }

        public void OnCollisionEnter(Collision collision)
        {

        }

        public void OnCollisionExit(Collision collision)
        {

        }

        public void OnCollisionStay(Collision collision)
        {

        }

        public virtual void OnDisable()
        {

        }

        public virtual void OnEnable()
        {

        }

        public void OnTriggerEnter(Collider Collider)
        {

        }

        public void OnTriggerExit(Collider Collider)
        {

        }

        public void OnTriggerStay(Collider Collider)
        {

        }

        public void SetAnimationTrigger(string parameter)
        {

        }

        public void StartAnimation(string parameter)
        {
            characterPoseStateMachine.StartAnimation(parameter);
        }

        public void StopAnimation(string parameter)
        {
            characterPoseStateMachine.StopAnimation(parameter);
        }

        public virtual void Update()
        {

        }

        public void UpdateTargetRotationData(float angle)
        {

        }
    }
}