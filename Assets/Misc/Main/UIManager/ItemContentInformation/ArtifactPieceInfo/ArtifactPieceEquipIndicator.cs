using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using TMPro;
using UnityEditor.Experimental;
using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
[RequireComponent(typeof(ArtifactPieceInfoDisplay))]
public class ArtifactPieceEquipIndicator : MonoBehaviour
{
    private ArtifactPieceInfoDisplay artifactPieceInfoDisplay;

    [SerializeField] private Image CheckImage;
    private CharacterScreenPanel characterScreenPanel;

    [Serializable]
    public class StatsHighlightContent
    {
        [field: SerializeField] public Sprite IndicatorSprite { get; private set; }
        [field: SerializeField] public Color32 Color { get; private set; }
    }

    [SerializeField] private StatsHighlightContent Default;
    [SerializeField] private StatsHighlightContent Highlight;

    private void Awake()
    {
        artifactPieceInfoDisplay = GetComponent<ArtifactPieceInfoDisplay>();
        characterScreenPanel = GetComponentInParent<CharacterScreenPanel>();
    }

    private void OnEnable()
    {
        artifactPieceInfoDisplay.OnArtifactBuffPieceStatChanged += ArtifactPieceInfoDisplay_OnArtifactBuffPieceStatChanged;
        ArtifactPieceInfoDisplay_OnArtifactBuffPieceStatChanged();
    }

    private void ArtifactPieceInfoDisplay_OnArtifactBuffPieceStatChanged()
    {
        if (artifactPieceInfoDisplay.artifactFamilySO == null)
        {
            SetHighlight(Default);
            return;
        }

        ArtifactFamily ArtifactFamily = characterScreenPanel.characterEquipmentManager.artifactEquipment.GetArtifactFamily(artifactPieceInfoDisplay.artifactFamilySO);

   
        if (ArtifactFamily != null && ArtifactFamily.GetTotalAmount() >= artifactPieceInfoDisplay.artifactBuffPieceStat.NoOfPiece)
        {
            SetHighlight(Highlight);
            return;
        }

        SetHighlight(Default);
    }

    private void SetHighlight(StatsHighlightContent StatsHighlightContent)
    {
        CheckImage.color = StatsHighlightContent.Color;
        artifactPieceInfoDisplay.SetTextColor(StatsHighlightContent.Color);
        CheckImage.sprite = StatsHighlightContent.IndicatorSprite;
    }

    private void OnDisable()
    {
        artifactPieceInfoDisplay.OnArtifactBuffPieceStatChanged -= ArtifactPieceInfoDisplay_OnArtifactBuffPieceStatChanged;
    }
}
