using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace CharacterDisplayScreen
{
    [RequireComponent(typeof(ModelsHandler))]
    [DisallowMultipleComponent]
    public class PoseController : MonoBehaviour
    {
        public ModelsHandler modelsHandler { get; private set; }
        private PoseStateMachine characterPoseStateMachine;

        private void Awake()
        {
            modelsHandler = GetComponent<ModelsHandler>();
            characterPoseStateMachine = new PoseStateMachine(modelsHandler);
        }

        private void OnEnable()
        {
            PoseMiscEvents.OnPoseChanged += PoseMiscEvents_OnPoseChanged;
            characterPoseStateMachine.OnEnable();
        }

        private void PoseMiscEvents_OnPoseChanged(PoseStateMachine.POSE_STATE_ENUM POSE_STATE_ENUM)
        {
            characterPoseStateMachine.ChangeState(POSE_STATE_ENUM);
        }

        private void OnDisable()
        {
            PoseMiscEvents.OnPoseChanged -= PoseMiscEvents_OnPoseChanged;
            characterPoseStateMachine.OnDisable();
        }

        private void OnDestroy()
        {
            characterPoseStateMachine.OnDestroy();
        }

        private void Update()
        {
            characterPoseStateMachine.Update();
        }
    }
}