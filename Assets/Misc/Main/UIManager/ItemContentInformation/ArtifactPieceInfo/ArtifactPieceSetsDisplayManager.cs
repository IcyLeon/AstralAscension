using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class ArtifactPieceSetsDisplayManager : MonoBehaviour
{
    private ObjectPool<ArtifactPieceInfoDisplay> pieceInfoPool;
    [SerializeField] private GameObject ArtifactPieceInfoPrefab;
    private ArtifactContentInformation artifactContentInformation;

    private void Awake()
    {
        Init();
    }

    private void ArtifactContentInformation_OnArtifactContentChanged()
    {
        UpdateVisual();
    }

    private void UpdateVisual()
    {
        Init();

        pieceInfoPool.ResetAll();

        ArtifactSO artifactSO = artifactContentInformation.artifactSO;

        if (artifactSO == null)
            return;

        foreach (var pieceStat in artifactContentInformation.artifactSO.ArtifactFamilySO.PieceBuffs)
        {
            SetArtifactBuffPieceStat(pieceStat, artifactSO.ArtifactFamilySO);
        }
    }

    private void SetArtifactBuffPieceStat(ArtifactBuffPieceStat ArtifactBuffPieceStat, ArtifactFamilySO ArtifactFamilySO)
    {
        ArtifactPieceInfoDisplay ArtifactPieceInfoDisplay = pieceInfoPool.GetPooledObject();

        if (ArtifactPieceInfoDisplay == null)
            return;

        ArtifactPieceInfoDisplay.SetArtifactBuffPieceStat(ArtifactBuffPieceStat, ArtifactFamilySO);
    }

    public ArtifactPieceInfoDisplay GetArtifactPieceInfoDisplay(int index)
    {
        return pieceInfoPool.At(index);
    }

    private void Init()
    {
        if (pieceInfoPool != null)
            return;

        artifactContentInformation = GetComponentInParent<ArtifactContentInformation>();
        artifactContentInformation.OnArtifactContentChanged += ArtifactContentInformation_OnArtifactContentChanged;
        pieceInfoPool = new ObjectPool<ArtifactPieceInfoDisplay>(ArtifactPieceInfoPrefab, transform, 3);
        UpdateVisual();
    }
}
