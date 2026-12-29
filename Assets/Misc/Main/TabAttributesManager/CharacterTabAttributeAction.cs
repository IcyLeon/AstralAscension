using CharacterDisplayScreen;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static CharacterDisplayScreen.PoseStateMachine;
using static CharacterTabAttributeActionManager;

[DisallowMultipleComponent]
public abstract class CharacterTabAttributeAction : MonoBehaviour
{
    [field: SerializeField] public TAB_ATTRIBUTE TabAttribute { get; private set; }
    [SerializeField] private CameraPanVirtualCam CameraPanVirtualCam;
    private CharacterTabAttributeActionManager actionManager;

    protected virtual void Awake()
    {
        actionManager = GetComponentInParent<CharacterTabAttributeActionManager>();
    }

    protected virtual void Start()
    {

    }

    private void OnEnable()
    {
    }

    private void OnDisable()
    {
    }


    public virtual void SetScreenPanel(CharacterScreenPanel Panel)
    {
    }

    public virtual void OnEnter()
    {
        OnReset();
    }

    public virtual void OnReset()
    {
        ResetCamera();
        PoseMiscEvents.ChangeState(GetPoseState());
    }

    protected virtual POSE_STATE_ENUM GetPoseState()
    {
        return POSE_STATE_ENUM.IDLE;
    }

    private void ResetCamera()
    {
        actionManager.cameraPanManager.ChangeCamera(GetCameraPanVirtualCam());
    }

    public CameraPanVirtualCam GetCameraPanVirtualCam()
    {
        return CameraPanVirtualCam;
    }

    public virtual void OnExit()
    {
        ResetCamera();
    }
}
