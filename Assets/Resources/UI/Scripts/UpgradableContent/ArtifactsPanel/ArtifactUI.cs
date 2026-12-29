using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArtifactUI : PanelUI
{
    private ArtifactPanelContent artifactPanelContent;
    [SerializeField] private GameObject MainPanel;
    [SerializeField] private BaseItemContent BaseItemContent;

    public Artifact artifact { get; private set; }

    private void Awake()
    {
        artifactPanelContent = GetComponentInChildren<ArtifactPanelContent>(true);
    }

    public ItemTypeTabGroup GetItemTypeTabGroup()
    {
        return artifactPanelContent.itemTypeTabGroup;
    }

    protected internal override void ClosePanel()
    {
        base.ClosePanel();
        MainPanel.SetActive(false);
    }

    protected internal override void OpenPanel()
    {
        base.OpenPanel();
        MainPanel.SetActive(true); // temp
    }

    private void OnEnable()
    {
        SubscribeEvents();
    }
    private void OnDisable()
    {
        UnsubscribeEvents();
    }

    private void OnDestroy()
    {
        UnsubscribeEvents();
    }

    private void SubscribeEvents()
    {
        artifactPanelContent.OnItemQualitySelect += ArtifactPanelContent_OnItemQualitySelect;
        ArtifactUIEvent.OnArtifactSelect += ArtifactUIEvent_OnArtifactSelect;
    }

    private void ArtifactUIEvent_OnArtifactSelect(Artifact Artifact)
    {
        BaseItemContent.SetIItem(Artifact);
    }

    private void UnsubscribeEvents()
    {
        artifactPanelContent.OnItemQualitySelect -= ArtifactPanelContent_OnItemQualitySelect;
        ArtifactUIEvent.OnArtifactSelect -= ArtifactUIEvent_OnArtifactSelect;
    }

    private void ArtifactPanelContent_OnItemQualitySelect(IData IData)
    {
        Select(IData as Artifact);
    }

    private void Select(Artifact Artifact)
    {
        if (Artifact == null)
            return;

        artifact = Artifact;
        ArtifactUIEvent.Select(artifact);
    }
}
