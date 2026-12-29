using Cinemachine;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FreeLookCameraPanVirtualCamera : CameraPanVirtualCam
{
    private float targetCameraDistance;
    private float cameraZoomSpeed;
    private float cameraZoomSmoothingSpeed;
    private float originalCameraDistance;

    protected override void Awake()
    {
        base.Awake();

        originalCameraDistance = cinemachine3rdPersonFollow.CameraDistance;
        cameraZoomSpeed = GetCameraPanSelectionDataSO().CameraZoomSpeed;
        cameraZoomSmoothingSpeed = GetCameraPanSelectionDataSO().CameraZoomSmoothingSpeed;
    }

    public override void OnEnter()
    {
        base.OnEnter();

        targetCameraDistance = originalCameraDistance;

        UpdateCameraDistance(targetCameraDistance);
    }

    protected override void Update()
    {
        base.Update();

        UpdateCameraDistance(Mathf.SmoothStep(cinemachine3rdPersonFollow.CameraDistance, targetCameraDistance, Time.unscaledDeltaTime * cameraZoomSmoothingSpeed));

    }

    private void UpdateCameraDistance(float val)
    {
        cinemachine3rdPersonFollow.CameraDistance = val;
    }

    public override void OnScroll(float delta)
    {
        base.OnScroll(delta);

        targetCameraDistance += Time.unscaledDeltaTime * cameraZoomSpeed * delta * -1f;
        ClampTargetCameraDistance();
    }

    private void ClampTargetCameraDistance()
    {
        targetCameraDistance = Mathf.Clamp(targetCameraDistance, GetCameraPanSelectionDataSO().CameraDistanceRange.x, GetCameraPanSelectionDataSO().CameraDistanceRange.y);
    }
}
