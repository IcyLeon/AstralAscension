using CharacterDisplayScreen;
using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using static CharacterDisplayScreen.PoseStateMachine;

public class ArtifactAction : CharacterTabAttributeAction
{
    [SerializeField] private ArtifactDisplay ArtifactDisplay;
    private ArtifactPanelController artifactPanelController;
    public ArtifactBubbleManager artifactBubbleManager { get; private set; }

    protected override void Awake()
    {
        base.Awake();
        InitBubbleManager();
    }

    private void InitBubbleManager()
    {
        if (artifactBubbleManager != null)
            return;

        artifactBubbleManager = ArtifactDisplay.GetComponentInChildren<ArtifactBubbleManager>(true);
    }

    protected override void Start()
    {
        base.Start();
        HideArtifactsBubble();
        ResetControllerState();
    }


    public override void SetScreenPanel(CharacterScreenPanel Panel)
    {
        base.SetScreenPanel(Panel);

        InitBubbleManager();

        if (artifactPanelController != null)
            return;

        artifactPanelController = new(this, Panel);
    }
    protected override POSE_STATE_ENUM GetPoseState()
    {
        return POSE_STATE_ENUM.ARTIFACT;
    }
    private void ShowArtifactsBubble()
    {
        if (artifactBubbleManager == null)
            return;

        artifactBubbleManager.ShowArtifactsBubble();
    }

    private void HideArtifactsBubble()
    {
        if (artifactBubbleManager == null)
            return;

        artifactBubbleManager.HideArtifactsBubble();
    }


    public override void OnEnter()
    {
        base.OnEnter();
        ShowArtifactsBubble();
    }

    public override void OnExit()
    {
        base.OnExit();
        HideArtifactsBubble();
    }

    private void OnDestroy()
    {
        DestroyPanelController();
    }

    private void ResetControllerState()
    {
        if (artifactPanelController == null)
            return;

        artifactPanelController.ResetControllerState();
    }


    private void DestroyPanelController()
    {
        if (artifactPanelController == null)
            return;

        artifactPanelController.OnDestroy();

    }
}
