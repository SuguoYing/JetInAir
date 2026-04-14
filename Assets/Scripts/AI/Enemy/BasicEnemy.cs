using UnityEngine;
using System.Collections;

namespace JetInAir.Character.Enemy
{
    public class BasicEnemy : EnemyBase
    {
        [Header("基础敌人设置")]
        public float wanderRadius = 3f;
        public float changeDirectionInterval = 2f;
        public float playerChaseDistance = 5f;
        
        private Vector2 wanderDirection;
        private float directionChangeTimer;
        private bool isChasing = false;
        public void Init()
        {
            // 设定类型
            this.enemyType = EnemyType.Basic;
            // 应用基础参数到基类
            this.chaseDistance = playerChaseDistance;
            this.changeDirectionInterval = changeDirectionInterval;
            base.Init();
        }
        protected override void SetupBehavior()
        {
            // 使用基类FSM，参数由本类字段提供
        }
        
        protected override void Update()
        {
            base.Update();
        }
        
        // 基类FSM已处理游荡/追逐/开火
        
        private void ChangeWanderDirection() { }
        
        protected override void OnTargetDetected()
        {
            base.OnTargetDetected();
        }
        
        public override void OnSpawn()
        {
            base.OnSpawn();
            isChasing = false;
        }
        
        // 对象池接口由基类实现
    }
}