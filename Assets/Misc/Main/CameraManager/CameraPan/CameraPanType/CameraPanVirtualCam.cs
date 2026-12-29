using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;
using Unity.VisualScripting;
using System;

[RequireComponent(typeof(CinemachineVirtualCamera))]
[DisallowMultipleComponent]
public abstract class CameraPanVirtualCam : MonoBehaviour
{
    private CameraPanManager cameraPanManager;
    private Quaternion originalRotation;
    private Quaternion currentRotation;

    private CinemachineVirtualCamera VirtualCamera;
    public Cinemachine3rdPersonFollow cinemachine3rdPersonFollow { get; private set; }

    protected virtual void Awake()
    {
        cameraPanManager = GetComponentInParent<CameraPanManager>();
        VirtualCamera = GetComponent<CinemachineVirtualCamera>();
        cinemachine3rdPersonFollow = VirtualCamera.GetCinemachineComponent<Cinemachine3rdPersonFollow>();
        Init();
        ResetRotation();
    }

    public CameraPanSelectionDataSO GetCameraPanSelectionDataSO()
    {
        return cameraPanManager.CameraPanSelectionDataSO;
    }

    private void Init()
    {
        if (cameraPanManager == null)
        {
            Debug.LogError(gameObject.name + "is not the child of CameraPanManager!");
            return;
        }
        originalRotation = cinemachine3rdPersonFollow.FollowTargetRotation;
    }

    public virtual void OnEnter()
    {
        gameObject.SetActive(true);
    }

    public float GetCameraDistance()
    {
        return cinemachine3rdPersonFollow.CameraDistance;
    }

    public virtual void OnExit()
    {
        ResetRotation();
        gameObject.SetActive(false);
    }

    public virtual void OnDrag(Vector2 delta)
    {
        Vector3 rotationAngles = currentRotation.eulerAngles;

        rotationAngles.x += Time.unscaledDeltaTime * GetCameraPanSelectionDataSO().CameraRotationSpeed * delta.y * -1f; 
        rotationAngles.y += Time.unscaledDeltaTime * GetCameraPanSelectionDataSO().CameraRotationSpeed * delta.x;       



        if (rotationAngles.x > 180f)
            rotationAngles.x -= 360f;
        if (rotationAngles.x < -180f)
            rotationAngles.x += 360f;

        rotationAngles.x = Mathf.Clamp(rotationAngles.x, -65f, 65f);

        currentRotation = Quaternion.Euler(rotationAngles.x, rotationAngles.y, rotationAngles.z);
    }


    private void ResetRotation()
    {
        currentRotation = originalRotation;
    }

    public virtual void OnScroll(float delta)
    {
    }

    protected virtual void Update()
    {
        VirtualCamera.Follow.rotation = Quaternion.Lerp(VirtualCamera.Follow.rotation, currentRotation, Time.unscaledDeltaTime * GetCameraPanSelectionDataSO().CameraRotationSmoothingSpeed);
    }
}
