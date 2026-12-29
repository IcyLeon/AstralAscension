using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using ArtifactPanel;

namespace ArtifactPanel
{
    public class SelectionController : IdleController
    {
        private ArtifactSphereMouseMotion artifactSphereMouseMotion;
        public SelectionController(ArtifactPanelController ArtifactPanelController) : base(ArtifactPanelController)
        {
        }

        public override void OnEnter()
        {
            base.OnEnter();
            artifactBubbleManager.EnableSelectedBubble();
            EnableArtifactSphereMouseMotion();
        }

        private void EnableArtifactSphereMouseMotion()
        {
            if (artifactSphereMouseMotion == null)
            {
                artifactSphereMouseMotion = artifactBubbleManager.AddComponent<ArtifactSphereMouseMotion>();
                return;
            }
            artifactSphereMouseMotion.enabled = true;
        }

        private void DisableArtifactSphereMouseMotion()
        {
            if (artifactSphereMouseMotion == null)
            {
                return;
            }
            artifactSphereMouseMotion.enabled = false;
        }

        public override void OnExit()
        {
            base.OnExit();

            DisableArtifactSphereMouseMotion();
        }

        protected override void OnSubscribeEvents()
        {
            base.OnSubscribeEvents();

            artifactBubbleManager.OnArtifactBubbleSelected += ArtifactAction_OnArtifactBubbleSelected;
        }

        private void ArtifactAction_OnArtifactBubbleSelected(ArtifactBubble ArtifactBubble)
        {
            artifactPanelController.OpenPanel();
        }

        protected override void OnUnsubscribeEvents()
        {
            base.OnUnsubscribeEvents();

            artifactBubbleManager.OnArtifactBubbleSelected -= ArtifactAction_OnArtifactBubbleSelected;
        }
    }
}
