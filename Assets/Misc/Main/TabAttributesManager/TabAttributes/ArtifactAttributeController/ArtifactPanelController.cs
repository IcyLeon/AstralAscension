using System;
using System.Collections.Generic;
using UnityEngine;
using ArtifactPanel;

public class ArtifactPanelController
{
    public enum STATE
    {
        NONE,
        SELECTED
    }

    private Dictionary<STATE, BaseController> baseController = new();
    public ArtifactAction artifactAction { get; }
    public ArtifactUI artifactUI { get; }
    private BaseController currentController;


    private void AddState(STATE State, BaseController ArtifactActionBaseController)
    {
        if (GetState(State) != null)
            return;

        baseController[State] = ArtifactActionBaseController;
    }


    private BaseController GetState(STATE State)
    {
        if (baseController.TryGetValue(State, out BaseController cont))
            return cont;

        return null;
    }
    public ArtifactPanelController(ArtifactAction ArtifactAction, CharacterScreenPanel CharacterScreenPanel)
    {
        artifactAction = ArtifactAction;
        artifactUI = CharacterScreenPanel.GetComponentInChildren<ArtifactUI>(true);
        artifactUI.OnOpen += ArtifactInformationUI_OnOpen;

        AddState(STATE.NONE, new SelectionController(this));
        AddState(STATE.SELECTED, new BubbleTabSelectedController(this));

        ChangeController(STATE.NONE);
    }

    private void ArtifactInformationUI_OnOpen()
    {
        ChangeController(STATE.SELECTED);
    }

    public ItemTypeTabGroup GetItemTypeTabGroup()
    {
        return artifactUI.GetItemTypeTabGroup();
    }

    public void OpenPanel()
    {
        artifactUI.Open();
    }

    public void ChangeController(STATE State)
    {
        if (GetState(State) == currentController)
            return;

        if (currentController != null)
        {
            currentController.OnExit();
        }

        currentController = GetState(State);

        if (currentController != null)
        {
            currentController.OnEnter();
        }


    }

    public void ResetControllerState()
    {
        if (currentController == GetState(STATE.NONE))
            return;

        ChangeController(STATE.NONE);
    }

    public void OnDestroy()
    {
        ExitCurrentController();
        DestroyAllController();
    }

    private void ExitCurrentController()
    {
        if (currentController == null)
            return;

        currentController.OnExit();
    }

    private void DestroyAllController()
    {
        if (baseController == null)
            return;

        foreach(var state in baseController)
        {
            baseController[state.Key].OnDestroy();
        }

        artifactUI.OnOpen -= ArtifactInformationUI_OnOpen;
    }
}
