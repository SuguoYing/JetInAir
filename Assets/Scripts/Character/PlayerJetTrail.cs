using System;
using JetInAir.EffectSystem;
using UnityEngine;

namespace JetInAir.Character
{
    public class PlayerJetTrail:MonoBehaviour,ICharacterController
    {
        public PoolParameter tailGasPoolParameter;
        public Transform gasPos;
        public float minSpacing = 0.15f;     // 气泡最小间距（值越小越密集）
        public Vector2 scaleRange = new Vector2(0.5f, 1.2f); // 气泡大小范围
        public Vector2 rotationRange = new Vector2(0, 360); // 旋转范围
        public int bubbleVariations = 3;    // 气泡形状变种数量（对应不同Sprite）
        private Vector3 lastTrailPos;
        private ObjectPool<TailGas> tailGasPool;

        private bool isActivate = true;

        public void SetActivate() => isActivate = true;
        public void SetDeactivate() => isActivate = false;
        public PlayerController playerController { get; set; }
        
        public void OnInit()
        {
            lastTrailPos = transform.position;
            tailGasPool = ObjectPoolManager.Instance.CreatePool<TailGas>(tailGasPoolParameter);
        }

        public void OnUpdate()
        {
            if(!isActivate) return;
            if (playerController.IsCoasting) return;
            // 计算移动距离
            float distance = Vector3.Distance(transform.position, lastTrailPos);
            if (distance >= minSpacing)
            {
                GenerateTrailBubble();
                lastTrailPos = transform.position;
            }
        }
        private void GenerateTrailBubble()
        {
            GameObject bubble =  tailGasPool.Get();
            if(bubble == null) return;
            bubble.transform.position = gasPos.position;
            TailGas comp = bubble.GetComponent<TailGas>();
            int randomShape = UnityEngine.Random.Range(0, bubbleVariations);
            comp.SetAnim(randomShape);
            // 随机缩放、旋转
            float randomScale = UnityEngine.Random.Range(scaleRange.x, scaleRange.y);
            bubble.transform.localScale = new Vector3(randomScale, randomScale);
            float randomRot = UnityEngine.Random.Range(rotationRange.x, rotationRange.y);
            bubble.transform.rotation = Quaternion.Euler(0, 0, randomRot);
        }

        public void OnEnd()
        {
            SetDeactivate();
        }
    }
}