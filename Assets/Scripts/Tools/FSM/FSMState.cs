using UnityEngine;

namespace JetInAir
{
    /// <summary>
    /// 有限状态机状态基类，支持泛型指定拥有者类型
    /// </summary>
    /// <typeparam name="T">状态机拥有者类型（如Player、Enemy等）</typeparam>
    public abstract class FSMState<T> where T : class
    {
        protected T owner;
        protected FSM<T> fsm;
        
        public string StateName => GetType().Name;
        
        /// <summary>
        /// 初始化状态（由FSM自动调用）
        /// </summary>
        public void Initialize(T owner, FSM<T> fsm)
        {
            this.owner = owner;
            this.fsm = fsm;
            OnInitialize();
        }
        
        /// <summary>
        /// 状态首次初始化（可重写）
        /// </summary>
        protected virtual void OnInitialize() { }
        
        /// <summary>
        /// 进入状态
        /// </summary>
        public virtual void OnEnter() { }
        
        /// <summary>
        /// 状态更新（每帧调用）
        /// </summary>
        public virtual void OnUpdate(float deltaTime) { }
        
        /// <summary>
        /// 固定更新（物理帧调用）
        /// </summary>
        public virtual void OnFixedUpdate(float fixedDeltaTime) { }
        
        /// <summary>
        /// 离开状态
        /// </summary>
        public virtual void OnExit() { }
        
        /// <summary>
        /// 处理消息/事件
        /// </summary>
        public virtual bool OnMessage(object msg) => false;
    }
}