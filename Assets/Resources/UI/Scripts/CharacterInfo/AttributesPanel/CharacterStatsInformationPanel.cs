using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CharacterStatsInformationPanel : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI CharacterNameTxt;
    [SerializeField] private TextMeshProUGUI CharacterDescTxt;
    private CharacterEquipmentManager characterEquipmentManager;
    private CharacterScreenPanel characterScreenPanel;

    private void Awake()
    {
        characterScreenPanel = GetComponentInParent<CharacterScreenPanel>();
    }

    private void OnEnable()
    {
        characterScreenPanel.OnCharacterIconSelected += CharacterScreenPanel_OnIconSelected;
        CharacterScreenPanel_OnIconSelected();
    }

    private void OnDisable()
    {
        characterScreenPanel.OnCharacterIconSelected -= CharacterScreenPanel_OnIconSelected;
    }

    private void CharacterScreenPanel_OnIconSelected()
    {
        characterEquipmentManager = characterScreenPanel.characterEquipmentManager;

        if (characterEquipmentManager == null)
            return;

        CharacterNameTxt.text = characterEquipmentManager.charactersSO.GetName();
        CharacterDescTxt.text = characterEquipmentManager.charactersSO.GetDescription();
    }
}
