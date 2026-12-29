using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class ArtifactPieceInfoDisplay : MonoBehaviour
{
    public ArtifactBuffPieceStat artifactBuffPieceStat { get; private set; }
    public ArtifactFamilySO artifactFamilySO { get; private set; }
    [SerializeField] protected TextMeshProUGUI ArtifactPieceTxt;
    public event Action OnArtifactBuffPieceStatChanged;

    private void UpdateVisual()
    {
        ArtifactPieceTxt.text = artifactBuffPieceStat.NoOfPiece + "-Piece Set: " + artifactBuffPieceStat.Description;
    }

    public void SetArtifactBuffPieceStat(ArtifactBuffPieceStat ArtifactBuffPieceStat, ArtifactFamilySO ArtifactFamilySO)
    {
        artifactBuffPieceStat = ArtifactBuffPieceStat;
        artifactFamilySO = ArtifactFamilySO;
        UpdateVisual();
        OnArtifactBuffPieceStatChanged?.Invoke();
    }


    public void SetTextColor(Color32 color)
    {
        ArtifactPieceTxt.color = color;
    }
}
