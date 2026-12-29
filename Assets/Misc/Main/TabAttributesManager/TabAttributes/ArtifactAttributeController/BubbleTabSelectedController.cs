using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ArtifactPanel;

namespace ArtifactPanel
{
    public class BubbleTabSelectedController : BaseController
    {
        private ItemTypeTabGroup itemTypeTabGroup;
        private ArtifactBubble currentArtifactBubble;

        public BubbleTabSelectedController(ArtifactPanelController ArtifactPanelController) : base(ArtifactPanelController)
        {
            artifactBubbleManager.OnArtifactBubbleSelected += ArtifactAction_OnArtifactBubbleSelected;
        }

        public override void OnEnter()
        {
            base.OnEnter();
        }

        public override void OnExit()
        {
            base.OnExit();
            EnableRotation();
        }

        protected override void OnSubscribeEvents()
        {
            base.OnSubscribeEvents();
            artifactPanelController.artifactUI.OnClose += TransitBackToSelection;
            artifactBubbleManager.OnArtifactBubbleSelected += ItemTypeTabGroup_OnArtifactBubbleSelected;
            SubscribeTabGroupEvents();
        }

        public override void OnDestroy()
        {
            base.OnDestroy();
            artifactBubbleManager.OnArtifactBubbleSelected -= ArtifactAction_OnArtifactBubbleSelected;
        }

        protected override void OnUnsubscribeEvents()
        {
            base.OnUnsubscribeEvents();
            artifactPanelController.artifactUI.OnClose -= TransitBackToSelection;
            artifactBubbleManager.OnArtifactBubbleSelected -= ItemTypeTabGroup_OnArtifactBubbleSelected;
            UnsubscribeTabGroupEvents();
        }


        private void TransitBackToSelection()
        {
            artifactPanelController.ResetControllerState();
        }


        private void ItemTypeTabGroup_OnItemTypeTabOptionSelect(ItemTypeTabOption ItemTypeTabOption)
        {
            artifactBubbleManager.SelectArtifactBubble(ItemTypeTabOption.ItemTypeSO);
        }

        private void ArtifactAction_OnArtifactBubbleSelected(ArtifactBubble ArtifactBubble)
        {
            currentArtifactBubble = ArtifactBubble;
        }

        private void ItemTypeTabGroup_OnArtifactBubbleSelected(ArtifactBubble ArtifactBubble)
        {
            if (currentArtifactBubble == null)
                return;

            itemTypeTabGroup.SelectItemTypeTabOption(currentArtifactBubble.ArtifactTypeSO);
        }

        private void SubscribeTabGroupEvents()
        {
            itemTypeTabGroup = artifactPanelController.GetItemTypeTabGroup();

            if (itemTypeTabGroup == null)
                return;

            itemTypeTabGroup.OnItemTypeTabOptionSelect += ItemTypeTabGroup_OnItemTypeTabOptionSelect;

            itemTypeTabGroup.SelectItemTypeTabOption(currentArtifactBubble.ArtifactTypeSO);
        }

        private void UnsubscribeTabGroupEvents()
        {
            if (itemTypeTabGroup == null)
                return;

            itemTypeTabGroup.OnItemTypeTabOptionSelect -= ItemTypeTabGroup_OnItemTypeTabOptionSelect;
        }
    }
}