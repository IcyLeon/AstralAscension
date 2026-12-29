using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class LookAtTargetOffset : MonoBehaviour
{
    [SerializeField] private AnimationCurve MagitudeScaler;
    [SerializeField] private float transitionSpeed;
    private LookAtTargetOffsetData lookAtTargetOffsetData;
    private CameraPanVirtualCam cameraPanVirtualCam;
    private Vector3 originalPosition;
    private Vector3 targetPosition;
    private Camera cameraMain;

    private void Awake()
    {
        cameraMain = Camera.main;
    }

    private void OnEnable()
    {
        CharacterDisplayMiscEvent.OnCharacterShowcase += CharacterDisplayMiscEvent_OnCharacterShowcase;
        TabAttributesMiscEvent.OnCameraSwitch += TabAttributesMiscEvent_OnCameraSwitch;
    }

    private void TabAttributesMiscEvent_OnCameraSwitch(CameraPanVirtualCam CameraPanVirtualCam)
    {
        cameraPanVirtualCam = CameraPanVirtualCam;
        UpdateTargetPosition();
    }


    private void UpdateTargetPosition()
    {
        if (lookAtTargetOffsetData == null || cameraPanVirtualCam == null)
            return;

        Vector3 startToEndVector = lookAtTargetOffsetData.FromStartToEnd();

        Vector3 targetDir = cameraPanVirtualCam.cinemachine3rdPersonFollow.FollowTarget.position - cameraMain.transform.position;

        float maxDistance = cameraPanVirtualCam.GetCameraPanSelectionDataSO().CameraDistanceRange.y;
        float minDistance = cameraPanVirtualCam.GetCameraPanSelectionDataSO().CameraDistanceRange.x;
        float lengthOffset = maxDistance - targetDir.magnitude;

        float scale = lengthOffset / (maxDistance - minDistance);

        targetPosition = originalPosition + startToEndVector * MagitudeScaler.Evaluate(scale);
    }

    private void Update()
    {
        UpdateTargetPosition();
        SmoothTargetPosition();
    }


    private void CharacterDisplayMiscEvent_OnCharacterShowcase(CharactersSO CharactersSO, ModelsHandler ModelsHandler)
    {
        lookAtTargetOffsetData = ModelsHandler.GetComponentInChildren<LookAtTargetOffsetData>();
        UpdateOriginalPosition(lookAtTargetOffsetData.GetStartingPosition());
    }

    private void SmoothTargetPosition()
    {
        UpdatePosition(Vector3.Lerp(transform.position, targetPosition, Time.unscaledDeltaTime * transitionSpeed));
    }

    private void UpdatePosition(Vector3 pos)
    {
        transform.position = pos;
    }

    private void UpdateOriginalPosition(Vector3 pos)
    {
        originalPosition = pos;
    }

    private void OnDisable()
    {
        CharacterDisplayMiscEvent.OnCharacterShowcase -= CharacterDisplayMiscEvent_OnCharacterShowcase;
        TabAttributesMiscEvent.OnCameraSwitch -= TabAttributesMiscEvent_OnCameraSwitch;
    }
}
