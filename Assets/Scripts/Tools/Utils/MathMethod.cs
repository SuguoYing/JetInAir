using UnityEngine;

namespace JetInAir
{
    public static class MathMethod
    {
        /// <summary>
        /// 二次贝塞尔曲线
        /// </summary>
        public static Vector2 Bezier(float t, Vector2 a, Vector2 b, Vector2 c)
        {
            var ab = Vector2.Lerp(a, b, t);
            var bc = Vector2.Lerp(b, c, t);
            return Vector2.Lerp(ab, bc, t);
        }

        /// <summary>
        /// 三次贝塞尔曲线
        /// </summary>
        public static Vector2 CubicBezier(float t, Vector2 a, Vector2 b, Vector2 c, Vector2 d)
        {
            var ab_bc = Bezier(t, a, b, c);
            var bc_cd = Bezier(t, b, c, d);
            return Vector2.Lerp(ab_bc, bc_cd, t);
        }

        /// <summary>
        /// 计算两点之间的贝塞尔曲线控制点
        /// </summary>
        public static Vector2 CalculateBezierControlPoint(Vector2 start, Vector2 end, float curveStrength = 0.5f)
        {
            Vector2 direction = (end - start).normalized;
            float distance = Vector2.Distance(start, end);
            Vector2 midPoint = (start + end) * 0.5f;
            
            // 计算垂直方向
            Vector2 perpendicular = new Vector2(-direction.y, direction.x);
            
            // 控制点在垂直方向上偏移
            return midPoint + perpendicular * (distance * curveStrength);
        }


    }
}