using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ArtifactPanel
{
    public abstract class BaseController
    {
        protected ArtifactPanelController artifactPanelController;
        protected ArtifactBubbleManager artifactBubbleManager;

        public BaseController(ArtifactPanelController ArtifactPanelController)
        {
            artifactPanelController = ArtifactPanelController;
            artifactBubbleManager = artifactPanelController.artifactAction.artifactBubbleManager;
        }

        public virtual void OnEnter()
        {
            OnSubscribeEvents();
        }

        public virtual void OnExit()
        {
            OnUnsubscribeEvents();
        }

        protected virtual void OnSubscribeEvents()
        {

        }
        protected virtual void OnUnsubscribeEvents()
        {

        }

        public virtual void OnDestroy()
        {
        }


        protected void EnableRotation()
        {
            if (artifactBubbleManager == null)
                return;

            artifactBubbleManager.EnableRotation();
        }
        protected void VisibleAllArtifactBubble()
        {
            artifactBubbleManager.ToggleAllArtifactBubble(true);
        }

        protected void DisableRotation()
        {
            if (artifactBubbleManager == null)
                return;

            artifactBubbleManager.DisableRotation();
        }
    }
}