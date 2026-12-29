using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class OutfitAttributesPanel : TabAttributesPanel
{
    public SkinStorage skinStorage { get; private set; }
    private CharacterScreenPanel characterScreenPanel;
    public event Action OnCharacterChanged;

    protected override void Awake()
    {
        base.Awake();
        characterScreenPanel = GetComponentInParent<CharacterScreenPanel>();
    }

    protected override void Start()
    {
        base.Start();
        CharacterScreenPanel_OnCharacterIconSelected();
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        OutfitMiscEvent.OnSkinApply += OutfitMiscEvent_OnSkinApply;
        OutfitMiscEvent.OnSkinSelected += OutfitMiscEvent_OnSkinSelected;
        characterScreenPanel.OnCharacterIconSelected += CharacterScreenPanel_OnCharacterIconSelected;
    }

    private void OutfitMiscEvent_OnSkinSelected(SkinSO SkinSO)
    {
        TabAttributesMiscEvent.Reset();
    }

    private void OutfitMiscEvent_OnSkinApply(SkinSO SkinSO)
    {
        TabAttributesMiscEvent.Reset();
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        OutfitMiscEvent.OnSkinApply -= OutfitMiscEvent_OnSkinApply;
        OutfitMiscEvent.OnSkinSelected -= OutfitMiscEvent_OnSkinSelected;
        characterScreenPanel.OnCharacterIconSelected -= CharacterScreenPanel_OnCharacterIconSelected;
        CharacterScreenPanel_OnCharacterIconSelected();
    }

    private void CharacterScreenPanel_OnCharacterIconSelected()
    {
        skinStorage = CharacterManager.instance.GetSkinStorage(characterScreenPanel.characterEquipmentManager.charactersSO.ProfileSO);
        OnCharacterChanged?.Invoke();
    }
}
