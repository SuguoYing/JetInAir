using System;
using UnityEngine;

namespace JetInAir.UISystem
{
    public class UIPanelBase:MonoBehaviour
    {
        public UIPanelType PanelType { get; protected set; }
        public UIPanelRenderType RenderType { get; protected set; }
        public UIPanelSortType SortType { get; protected set; }
        public bool IsActivate { get; private set; } = true;
        public bool updateForce;
        public void Activate() => IsActivate = true;
        public void Deactivate() => IsActivate = false;
        public virtual void OnUpdate()
        {
            if (!IsActivate || !updateForce) return;
        }
    }
}