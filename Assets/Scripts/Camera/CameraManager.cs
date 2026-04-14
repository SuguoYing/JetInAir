using JetInAir.EffectSystem;
using UnityEngine;
namespace JetInAir
{
    public class CameraManager:MonoSingleton<CameraManager>
    {
        public FollowCamera followCamera;
        public ParallaxCamera parallaxCamera;
        public void SetTarget(Transform t)
        {
            if (followCamera == null) followCamera = Camera.main != null ? Camera.main.GetComponent<FollowCamera>() : null;
            if (followCamera != null) followCamera.target = t;
        }
        public void SetBoundary(float xMin,float xMax,float yMin,float yMax)
        {
            if (followCamera == null) followCamera = Camera.main != null ? Camera.main.GetComponent<FollowCamera>() : null;
            if (followCamera != null) followCamera.SetBoundary(xMin,xMax,yMin,yMax);
        }
        public void Shake(float duration = 0.35f,float amplitudeMin = 0.1f,float amplitudeMax = 0.3f)
        {
            if (followCamera == null) followCamera = Camera.main != null ? Camera.main.GetComponent<FollowCamera>() : null;
            if (followCamera != null) followCamera.ShakeCamera(duration, amplitudeMin, amplitudeMax);
        }
        public void Zoom(bool zoomIn = true, float duration = 0.25f)
        {
            if (followCamera == null) followCamera = Camera.main != null ? Camera.main.GetComponent<FollowCamera>() : null;
            if (followCamera != null) followCamera.ZoomCamera(zoomIn, duration);
        }
    }
}