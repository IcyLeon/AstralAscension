using UnityEngine;

/// <summary>
/// Keeps an interior-facing skydome centred on the active camera.
/// Add this component to the sphere that has the CharacterSkydome material.
/// </summary>
[ExecuteAlways]
public sealed class SkydomeFollowCamera : MonoBehaviour
{
    [SerializeField] private Camera targetCamera;

    private void LateUpdate()
    {
        if (targetCamera == null)
            targetCamera = Camera.main;

        if (targetCamera != null)
            transform.position = targetCamera.transform.position;
    }
}
