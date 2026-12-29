using System;
using System.Collections;
using System.Collections.Generic;

public class ArtifactEquipment : CharacterEquipment
{
    private Dictionary<ArtifactFamilySO, ArtifactFamily> artifactFamilyList = new();
    public readonly Dictionary<ItemTypeSO, Artifact> artifactList = new();
    public delegate void OnArtifactFamilyEvent(ArtifactFamily ArtifactFamily);
    public event OnArtifactFamilyEvent OnArtifactFamilyAdd;
    public event OnArtifactFamilyEvent OnArtifactFamilyRemove;

    public delegate void OnArtifactEquippedEvent(Artifact Artifact);
    public event OnArtifactEquippedEvent OnArtifactEquip;
    public event OnArtifactEquippedEvent OnArtifactUnEquip;
    public event Action OnArtifactChanged;

    public ArtifactEquipment() : base()
    {
    }

    public override void Equip(IData Item)
    {
        Artifact artifact = Item as Artifact;
        ArtifactFamilySO artifactFamilySO = artifact.artifactSO.ArtifactFamilySO;

        if (!artifactFamilyList.ContainsKey(artifactFamilySO))
        {
            ArtifactFamily ArtifactFamily = artifactFamilySO.CreateArtifactFamily();
            ArtifactFamily.OnFamilyRemove += ArtifactFamily_OnFamilyRemove;
            artifactFamilyList.Add(artifactFamilySO, ArtifactFamily);
            OnArtifactFamilyAdd?.Invoke(ArtifactFamily);
        }

        artifactFamilyList[artifactFamilySO].Add(artifact);
        artifactList.Add(Item.GetTypeSO(), artifact);
        OnArtifactEquip?.Invoke(artifact);
        OnArtifactChanged?.Invoke();
    }

    public void OnDestroy()
    {
        foreach(var ArtifactFamily in artifactFamilyList.Values)
        {
            ArtifactFamily.OnDestroy();
        }
    }

    public override void UnEquip(IData Item)
    {
        Artifact Artifact = Item as Artifact;
        artifactFamilyList[Artifact.artifactSO.ArtifactFamilySO].Remove(Artifact);
        artifactList.Remove(Item.GetTypeSO());
        OnArtifactUnEquip?.Invoke(Artifact);
        OnArtifactChanged?.Invoke();
    }

    private void ArtifactFamily_OnFamilyRemove(ArtifactFamily ArtifactFamily)
    {
        ArtifactFamily.OnFamilyRemove -= ArtifactFamily_OnFamilyRemove;
        artifactFamilyList.Remove(ArtifactFamily.artifactFamilySO);
        OnArtifactFamilyRemove?.Invoke(ArtifactFamily);
    }

    public override IData Find(ItemTypeSO ItemTypeSO)
    {
        if (artifactList.TryGetValue(ItemTypeSO, out Artifact artifact))
            return artifact;

        return null;
    }

    public ArtifactFamily GetArtifactFamily(ArtifactFamilySO ArtifactFamilySO)
    {
        if (!artifactFamilyList.TryGetValue(ArtifactFamilySO, out ArtifactFamily ArtifactFamily))
            return null;

        return ArtifactFamily;
    }
}
