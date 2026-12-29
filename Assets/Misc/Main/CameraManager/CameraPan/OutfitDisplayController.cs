using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class OutfitDisplayController
{
    private ModelsHandler modelsHandler;
    private SkinStorage skinStorage;

    public OutfitDisplayController()
    {
    }

    public void OnEnable()
    {
        OutfitMiscEvent.OnSkinSelected += SetSkinSO;
        OutfitMiscEvent.OnSkinApply += OutfitMiscEvent_OnSkinApply;
    }

    private void OutfitMiscEvent_OnSkinApply(SkinSO SkinSO)
    {
        if (SkinSO == null)
            return;

        skinStorage.EquipSkin(SkinSO);
    }

    public void DisplaySkin(ModelsHandler ModelsHandler)
    {
        modelsHandler = ModelsHandler;
        skinStorage = CharacterManager.instance.GetSkinStorage(modelsHandler.playerCharacterProfileSO);
        ResetCurrentEquippedSkin();
    }

    public void OnDisable()
    {
        OutfitMiscEvent.OnSkinSelected -= SetSkinSO;
        OutfitMiscEvent.OnSkinApply -= OutfitMiscEvent_OnSkinApply;
    }

    public void OnDestroy()
    {
    }

    private void ResetCurrentEquippedSkin()
    {
        if (skinStorage == null)
            return;

        SetSkinSO(skinStorage.currentSkinSO);
    }

    private void SetSkinSO(SkinSO SkinSO)
    {
        if (modelsHandler == null)
            return;

        modelsHandler.SetActiveSkin(SkinSO);
    }
}
