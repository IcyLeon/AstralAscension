using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArtifactFamily
{
    private Dictionary<ArtifactSO, Artifact> _artifacts { get; } = new();
    private ArtifactEffectFactoryManager ArtifactEffectFactoryManager;
    public ArtifactFamilySO artifactFamilySO { get; private set; }
    private ArtifactBuffInformation current;

    public delegate void OnArtifactBuffChanged(ArtifactBuffInformation ArtifactBuffInformation);
    public event OnArtifactBuffChanged OnArtifactBuffAdd;
    public event OnArtifactBuffChanged OnArtifactBuffRemove;

    public event Action<ArtifactFamily> OnFamilyRemove;

    public ArtifactFamily(ArtifactFamilySO ArtifactFamilySO)
    {
        artifactFamilySO = ArtifactFamilySO;
        ArtifactEffectFactoryManager = new ArtifactEffectFactoryManager(artifactFamilySO);
    }

    public void OnDestroy()
    {
        OnArtifactBuffAdd = OnArtifactBuffRemove = null;
    }

    public Artifact GetArtifact(ArtifactSO artifactSO)
    {
        if (_artifacts.TryGetValue(artifactSO, out Artifact artifact))
        {
            return artifact;
        }

        return null;
    }

    public int GetTotalAmount()
    {
        return _artifacts.Count;
    }

    public void Add(Artifact artifact)
    {
        _artifacts.Add(artifact.artifactSO, artifact);

        ArtifactBuffInformation nextBuff = ArtifactEffectFactoryManager.GetNextNode(current);

        if (nextBuff.IsEnough(GetTotalAmount()))
        {
            current = nextBuff;
            OnArtifactBuffAdd?.Invoke(current);
        }
    }

    //private void SetBuffIndex(int Index)
    //{
    //    buffIndex = Mathf.Clamp(Index, -1, ArtifactEffectFactoryManager.GetTotalPieceBuffs() - 1);
    //}

    public void Remove(Artifact artifact)
    {
        _artifacts.Remove(artifact.artifactSO);

        if (current != null && !current.IsEnough(GetTotalAmount()))
        {
            ArtifactBuffInformation prevBuff = current;
            current = current.parentNode;
            OnArtifactBuffRemove?.Invoke(prevBuff);
        }

        if (GetTotalAmount() == 0)
        {
            OnFamilyRemove?.Invoke(this);
        }
    }

    public int GetBuffCurrentIndex()
    {
        return -1;
    }
}
