using System;
using UnityEngine;

namespace JetInAir.EffectSystem
{
    public class ParallaxCamera:MonoBehaviour
    {
        public Action<float> onCameraTranslate;
        private float oldPosition;
        private void Start()
        {
            oldPosition = transform.position.x;
        }
 
        void Update()
        {
            if (!Mathf.Approximately(transform.position.x, oldPosition))
            {
                if (onCameraTranslate != null)
                {
                    float delta = oldPosition - transform.position.x;
                    onCameraTranslate(delta);
                }
 
                oldPosition = transform.position.x;
            }
        }
    }
}