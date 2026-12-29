using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace CharacterDisplayScreen
{
    public class PoseStateMachine : StateMachine
    {
        public enum POSE_STATE_ENUM
        {
            IDLE,
            PROFILE,
            ACTIONS,
            ARTIFACT
        }
        private Dictionary<POSE_STATE_ENUM, PoseState> PoseStateDic = new();
        public ModelsHandler modelsHandler { get; private set; }
        private Animator animator;
        private StateMachineManager stateMachineManager;

        public PoseStateMachine(ModelsHandler ModelsHandler) : base()
        {
            stateMachineManager = new StateMachineManager();
            modelsHandler = ModelsHandler;
            PoseStateInitialization();

            ModelsHandler_OnSkinChanged(modelsHandler.GetCurrentOutfit());
            stateMachineManager.StartState(GetPoseState(POSE_STATE_ENUM.IDLE));
        }

        private void PoseStateInitialization()
        {
            Add(POSE_STATE_ENUM.IDLE, new IdlePoseState(this));
            Add(POSE_STATE_ENUM.PROFILE, new ProfilePoseState(this));
            Add(POSE_STATE_ENUM.ARTIFACT, new ArtifactPoseState(this));
            Add(POSE_STATE_ENUM.ACTIONS, new ActionPoseState(this));
        }

        private void Add(POSE_STATE_ENUM POSE_STATE, PoseState PoseState)
        {
            if (PoseStateDic.ContainsKey(POSE_STATE))
                return;

            PoseStateDic.Add(POSE_STATE, PoseState);
        }

        public void OnAnimationTransition()
        {
            stateMachineManager.OnAnimationTransition();
        }

        public PoseState GetPoseState(POSE_STATE_ENUM pose)
        {
            if (!PoseStateDic.ContainsKey(pose))
                return PoseStateDic[POSE_STATE_ENUM.IDLE];

            return PoseStateDic[pose];
        }

        public override void OnEnable()
        {
            base.OnEnable();
            stateMachineManager.OnEnable();

            modelsHandler.OnSkinChanged += ModelsHandler_OnSkinChanged;
        }

        private void ModelsHandler_OnSkinChanged(GameObject Skin)
        {
            if (Skin == null)
                return;

            animator = Skin.GetComponent<Animator>();
        }

        public override void OnDisable()
        {
            base.OnDisable();
            stateMachineManager.OnDisable();

            modelsHandler.OnSkinChanged -= ModelsHandler_OnSkinChanged;
        }

        public override void OnDestroy()
        {
            base.OnDestroy();
        }

        public override void Update()
        {
            base.Update();
            stateMachineManager.Update();
        }

        public void StartAnimation(string parameter)
        {
            if (animator == null)
                return;

            animator.SetBool(parameter, true);
        }

        public void StopAnimation(string parameter)
        {
            if (animator == null)
                return;

            animator.SetBool(parameter, false);
        }

        public void SetAnimationTrigger(string parameter)
        {
            if (animator == null)
                return;

            animator.ResetTrigger(parameter);
            animator.SetTrigger(parameter);
        }

        public float GetNormalizedTime()
        {
            if (animator == null)
                return 1.0f;

            return animator.GetCurrentAnimatorStateInfo(0).normalizedTime;
        }

        public bool IsTag(string tag)
        {
            if (animator == null)
                return true;

            return animator.GetCurrentAnimatorStateInfo(0).IsTag(tag);
        }


        public void ChangeState(POSE_STATE_ENUM POSE_STATE_ENUM)
        {
            PoseState poseState = GetPoseState(POSE_STATE_ENUM);
            stateMachineManager.ChangeState(poseState);
        }
    }
}
