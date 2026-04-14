using UnityEngine;

namespace JetInAir
{
    public static class UnityUtil
    {
        public static Vector2 GetMousePosition()
        {
            Vector3 mousePos = Input.mousePosition;
            mousePos.z = -Camera.main.transform.position.z;
            Vector3 wPoint = Camera.main.ScreenToWorldPoint(mousePos);
            return wPoint;
        }
    }
}