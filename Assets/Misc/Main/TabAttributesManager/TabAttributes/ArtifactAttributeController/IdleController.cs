using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ArtifactPanel
{
    public class IdleController : BaseController
    {
        public IdleController(ArtifactPanelController ArtifactPanelController) : base(ArtifactPanelController)
        {
        }

        public override void OnEnter()
        {
            base.OnEnter();
            VisibleAllArtifactBubble();
            EnableRotation();
        }

        public override void OnExit()
        {
            base.OnExit();
        }
    }
}
