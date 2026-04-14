using System;
using UnityEngine;

namespace JetInAir
{
    public class FollowCamera:MonoBehaviour
    {
        public Transform target;
        private float time = default;
        private float shakeTimer = 0.5f;
        private float randPos = default;
        private float posMin = 0.2f;
        private float posMax = 0.5f;
        private float offsetZ = -10;
        public float defaultSize = 5f;
        public float zoomSize = 3f;
        private Camera cam;
        private Vector3 velocity;
        private bool useBoundary;
        private float xMin;
        private float xMax;
        private float yMin;
        private float yMax;
        private bool isZoomingIn;
        private float zoomLerp;
        private float zoomDuration = 0.25f;

        public void SetBoundary(float xMin, float xMax, float yMin, float yMax)
        {
            this.useBoundary = true;
            this.xMin = xMin;
            this.xMax = xMax;
            this.yMin = yMin;
            this.yMax = yMax;
        }

        public void Update()
        {
            if (cam == null)
            {
                cam = GetComponent<Camera>();
                if (cam == null) cam = Camera.main;
                if (cam != null) cam.orthographicSize = defaultSize;
            }
            if (isZoomingIn)
            {
                zoomLerp += Time.deltaTime / zoomDuration;
                if (cam != null) cam.orthographicSize = Mathf.Lerp(defaultSize, zoomSize, zoomLerp);
                if (zoomLerp >= 1f) isZoomingIn = false;
            }
            else if (zoomLerp > 0f && cam != null)
            {
                zoomLerp -= Time.deltaTime / zoomDuration;
                cam.orthographicSize = Mathf.Lerp(defaultSize, zoomSize, Mathf.Clamp01(zoomLerp));
            }
            if (shakeTimer > 0f)
            {
                shakeTimer -= Time.deltaTime;
            }
        }

        public void LateUpdate()
        {
            if (target == null) return;
            var desired = target.position;
            desired.z = offsetZ;
            if (shakeTimer > 0f)
            {
                float amp = UnityEngine.Random.Range(posMin, posMax);
                desired.x += UnityEngine.Random.Range(-amp, amp);
                desired.y += UnityEngine.Random.Range(-amp, amp);
            }
            var smoothed = Vector3.SmoothDamp(transform.position, desired, ref velocity, 0.1f);
            if (useBoundary)
            {
                smoothed.x = Mathf.Clamp(smoothed.x, xMin, xMax);
                smoothed.y = Mathf.Clamp(smoothed.y, yMin, yMax);
            }
            transform.position = smoothed;
        }

        public void ShakeCamera()
        {
            shakeTimer = 0.35f;
            posMin = 0.1f;
            posMax = 0.3f;
        }
        public void ZoomCamera()
        {
            if (cam == null)
            {
                cam = GetComponent<Camera>();
                if (cam == null) cam = Camera.main;
            }
            isZoomingIn = !isZoomingIn && Mathf.Approximately(zoomLerp,0f);
        }

        public void ShakeCamera(float duration, float amplitudeMin, float amplitudeMax)
        {
            shakeTimer = duration;
            posMin = amplitudeMin;
            posMax = amplitudeMax;
        }

        public void ZoomCamera(bool zoomIn, float duration)
        {
            zoomDuration = Mathf.Max(0.01f, duration);
            isZoomingIn = zoomIn;
            zoomLerp = zoomIn ? 0f : 1f;
        }
    }
}