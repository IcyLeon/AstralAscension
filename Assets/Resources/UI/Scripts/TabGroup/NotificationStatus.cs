using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
[RequireComponent(typeof(ItemTypeTabOption))]
public class NotificationStatus : MonoBehaviour
{
    private ItemTypeTabOption option;
    [SerializeField] private Image NotificationImage;
    private CharacterScreenPanel characterScreenPanel;
    private CharacterEquipmentManager characterEquipmentManager;

    private void Awake()
    {
        option = GetComponentInParent<ItemTypeTabOption>();
        characterScreenPanel = GetComponentInParent<CharacterScreenPanel>();
    }

    private void OnEnable()
    {
        characterScreenPanel.OnCharacterIconSelected += CharacterScreenPanel_OnCharacterIconSelected;
        CharacterScreenPanel_OnCharacterIconSelected();
    }

    private void OnDisable()
    {
        characterScreenPanel.OnCharacterIconSelected -= CharacterScreenPanel_OnCharacterIconSelected;
    }

    private void CharacterScreenPanel_OnCharacterIconSelected()
    {
        UnsubscribeEvents();
        characterEquipmentManager = characterScreenPanel.characterEquipmentManager;
        SubscribeEvents();
    }

    private void SubscribeEvents()
    {
        if (characterEquipmentManager == null)
            return;

        characterEquipmentManager.artifactEquipment.OnArtifactChanged += ArtifactEquipment_OnArtifactChanged;
        UpdateVisual();
    }

    private void UnsubscribeEvents()
    {
        if (characterEquipmentManager == null)
            return;

        characterEquipmentManager.artifactEquipment.OnArtifactChanged -= ArtifactEquipment_OnArtifactChanged;
    }

    private void ArtifactEquipment_OnArtifactChanged()
    {
        UpdateVisual();
    }

    private void UpdateVisual()
    {
        if (characterEquipmentManager == null)
            return;

        NotificationImage.gameObject.SetActive(characterEquipmentManager.artifactEquipment.Find(option.ItemTypeSO) == null);
    }

    private void OnDestroy()
    {
        UnsubscribeEvents();
    }
}
