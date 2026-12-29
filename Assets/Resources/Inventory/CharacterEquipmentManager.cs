using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class CharacterEquipmentManager
{
    public CharactersSO charactersSO { get; }

    private Dictionary<Type, CharacterEquipment> _equipmentMap = new();
    public ArtifactEquipment artifactEquipment { get; private set; }
    public EffectManager effectManager { get; private set; }

    public CharacterEquipmentManager(CharactersSO CharactersSO)
    {
        charactersSO = CharactersSO;
        artifactEquipment = new ArtifactEquipment();

        _equipmentMap[typeof(Artifact)] = artifactEquipment;
    }

    public void SetEffectManager(EffectManager effectManager)
    {
        this.effectManager = effectManager;
    }

    public void UnequipItem(UpgradableItems UpgradableItem)
    {
        if (UpgradableItem == null)
            return;

        UpgradableItem.Unequip();
        CharacterEquipment equipment = GetEquipmentMap(UpgradableItem.GetType());
        equipment.UnEquip(UpgradableItem);
    }


    private CharacterEquipment GetEquipmentMap(Type Type)
    {
        if (_equipmentMap.TryGetValue(Type, out var equipment))
        {
            return equipment;
        }

        return null;
    }

    public void EquipItem(UpgradableItems UpgradableItem)
    {
        CharacterEquipment equipment = GetEquipmentMap(UpgradableItem.GetType());
        equipment.Equip(UpgradableItem);
        UpgradableItem.Equip(charactersSO);
    }

    public IData GetExistingItem(UpgradableItems UpgradableItems)
    {
        return GetEquipmentMap(UpgradableItems.GetType()).Find(UpgradableItems.GetTypeSO());
    }
}
