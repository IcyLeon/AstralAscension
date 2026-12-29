using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class ModelsHandler : MonoBehaviour
{
    private Dictionary<SkinSO, GameObject> skinModelsDic = new();
    private SkinSO currentSelectedSkinSO;
    public PlayerCharacterProfileSO playerCharacterProfileSO { get; private set; }
    public event Action<GameObject> OnSkinChanged;

    public void SetPlayerCharacterProfileSO(CharacterProfileSO CharacterProfileSO)
    {
        PlayerCharacterProfileSO p = CharacterProfileSO as PlayerCharacterProfileSO;

        if (p == null || playerCharacterProfileSO == CharacterProfileSO)
            return;

        ResetList();
        playerCharacterProfileSO = p;
        SpawnSkins();
    }

    public GameObject GetCurrentOutfit()
    {
        if (currentSelectedSkinSO == null || !skinModelsDic.TryGetValue(currentSelectedSkinSO, out GameObject Skin))
            return null;

        return Skin;
    }


    private void SpawnSkins()
    {
        if (playerCharacterProfileSO == null)
            return;

        AddSkin(playerCharacterProfileSO.DefaultSkinSO);

        foreach (var s in playerCharacterProfileSO.SkinSOList)
        {
            AddSkin(s);
        }
    }

    private void AddSkin(SkinSO SkinSO)
    {
        if (SkinSO == null || skinModelsDic.ContainsKey(SkinSO))
            return;

        skinModelsDic.Add(SkinSO, SkinSO.LoadSkin(transform));
    }

    public void SetActiveSkin(SkinSO SkinSO)
    {
        if (SkinSO == null || !skinModelsDic.ContainsKey(SkinSO))
            return;

        currentSelectedSkinSO = SkinSO;

        foreach(var skinSOkey in skinModelsDic.Keys)
            skinModelsDic[skinSOkey].SetActive(currentSelectedSkinSO == skinSOkey);

        OnSkinChanged?.Invoke(skinModelsDic[currentSelectedSkinSO]);
    }


    private void ResetList()
    {
        if (playerCharacterProfileSO == null)
            return;

        foreach (var skinSOkey in skinModelsDic.Keys)
            Destroy(skinModelsDic[skinSOkey]);

        skinModelsDic.Clear();

    }
}
