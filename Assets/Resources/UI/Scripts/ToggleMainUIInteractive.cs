using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
[RequireComponent(typeof(GraphicRaycaster))]
public class ToggleMainUIInteractive : MonoBehaviour
{
    private GraphicRaycaster graphicRaycaster;

    private void Awake()
    {
        graphicRaycaster = GetComponent<GraphicRaycaster>();
    }

    private void OnEnable()
    {
        CharacterScreenMiscEvent.OnSceneLoad += CharacterScreenMiscEvent_OnSceneLoad;
        CharacterScreenMiscEvent.OnSceneUnload += CharacterScreenMiscEvent_OnSceneUnload;
    }

    private void OnDisable()
    {
        CharacterScreenMiscEvent.OnSceneLoad -= CharacterScreenMiscEvent_OnSceneLoad;
        CharacterScreenMiscEvent.OnSceneUnload -= CharacterScreenMiscEvent_OnSceneUnload;
    }

    private void CharacterScreenMiscEvent_OnSceneUnload()
    {
        ToggleRaycast(true);
    }

    private void CharacterScreenMiscEvent_OnSceneLoad(CharacterStorage CharacterStorage)
    {
        ToggleRaycast(false);
    }

    private void ToggleRaycast(bool active)
    {
        graphicRaycaster.enabled = active;
    }
}
