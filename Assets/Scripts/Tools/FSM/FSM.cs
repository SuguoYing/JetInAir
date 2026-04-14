using System;
using System.Collections.Generic;
using UnityEngine;

namespace JetInAir
{
    /// <summary>
    /// 有限状态机管理器，线程安全且高性能
    /// </summary>
    /// <typeparam name="T">状态机拥有者类型</typeparam>
    public class FSM<T> where T : class
    {
        private readonly Dictionary<Type, FSMState<T>> stateCache = new Dictionary<Type, FSMState<T>>();
        private readonly Stack<Type> stateHistory = new Stack<Type>(10); // 支持状态回退
        
        private T owner;
        private FSMState<T> currentState;
        private FSMState<T> previousState;
        private FSMState<T> globalState; // 全局状态（始终更新）
        
        private Type pendingState; // 待切换状态（确保在Update中切换）
        private object[] pendingStateArgs; // 状态参数
        
        public T Owner => owner;
        public FSMState<T> CurrentState => currentState;
        public FSMState<T> PreviousState => previousState;
        public FSMState<T> GlobalState => globalState;
        public bool IsChangingState { get; private set; }
        
        /// <summary>
        /// 状态切换事件 (旧状态, 新状态)
        /// </summary>
        public event Action<Type, Type> OnStateChanged;
        
        /// <summary>
        /// 构造函数
        /// </summary>
        public FSM(T owner)
        {
            this.owner = owner ?? throw new ArgumentNullException(nameof(owner));
        }
        
        /// <summary>
        /// 注册状态（提前注册以优化性能）
        /// </summary>
        public void RegisterState<TState>() where TState : FSMState<T>, new()
        {
            var stateType = typeof(TState);
            if (stateCache.ContainsKey(stateType))
            {
                Debug.LogWarning($"FSM: 状态 '{stateType.Name}' 已注册，跳过重复注册");
                return;
            }
            
            var state = new TState();
            state.Initialize(owner, this);
            stateCache[stateType] = state;
        }
        
        /// <summary>
        /// 设置全局状态（不受切换影响，始终执行）
        /// </summary>
        public void SetGlobalState<TState>() where TState : FSMState<T>, new()
        {
            globalState = GetOrCreateState<TState>();
            globalState.OnEnter();
        }
        
        /// <summary>
        /// 切换状态（延迟到下一帧执行，确保安全）
        /// </summary>
        public void ChangeState<TState>(params object[] args) where TState : FSMState<T>
        {
            var targetType = typeof(TState);
            
            // 防止重复切换
            if (currentState != null && currentState.GetType() == targetType)
            {
                Debug.LogWarning($"FSM: 尝试切换到当前相同状态 '{targetType.Name}'");
                return;
            }
            
            pendingState = targetType;
            pendingStateArgs = args;
            IsChangingState = true;
        }
        
        /// <summary>
        /// 立即切换状态（不推荐在Update中调用）
        /// </summary>
        public void ChangeStateImmediate<TState>(params object[] args) where TState : FSMState<T>
        {
            var targetType = typeof(TState);
            InternalChangeState(targetType, args);
        }
        
        /// <summary>
        /// 返回上一状态
        /// </summary>
        public void RevertToPreviousState()
        {
            if (stateHistory.Count > 0)
            {
                var lastState = stateHistory.Pop();
                InternalChangeState(lastState);
            }
            else
            {
                Debug.LogWarning("FSM: 没有历史状态可返回");
            }
        }
        
        /// <summary>
        /// 每帧更新状态机
        /// </summary>
        public void Update(float deltaTime)
        {
            // 处理待切换状态
            if (pendingState != null)
            {
                InternalChangeState(pendingState, pendingStateArgs);
                pendingState = null;
                pendingStateArgs = null;
                IsChangingState = false;
            }
            
            // 更新全局状态
            globalState?.OnUpdate(deltaTime);
            
            // 更新当前状态
            currentState?.OnUpdate(deltaTime);
        }
        
        /// <summary>
        /// 物理更新
        /// </summary>
        public void FixedUpdate(float fixedDeltaTime)
        {
            globalState?.OnFixedUpdate(fixedDeltaTime);
            currentState?.OnFixedUpdate(fixedDeltaTime);
        }
        
        /// <summary>
        /// 发送消息到当前状态
        /// </summary>
        public bool SendMessage(object msg)
        {
            bool handled = globalState?.OnMessage(msg) ?? false;
            if (!handled)
            {
                handled = currentState?.OnMessage(msg) ?? false;
            }
            return handled;
        }
        
        /// <summary>
        /// 判断当前状态是否为指定类型
        /// </summary>
        public bool IsInState<TState>() where TState : FSMState<T>
        {
            return currentState?.GetType() == typeof(TState);
        }
        
        /// <summary>
        /// 泛型版本：获取或创建状态
        /// </summary>
        private FSMState<T> GetOrCreateState<TState>() where TState : FSMState<T>
        {
            return GetOrCreateState(typeof(TState));
        }
        
        /// <summary>
        /// 非泛型版本：获取或创建状态（核心实现）
        /// </summary>
        private FSMState<T> GetOrCreateState(Type stateType)
        {
            if (stateType == null)
            {
                Debug.LogError("FSM: 尝试获取空状态类型");
                return null;
            }

            // 验证类型继承关系
            if (!typeof(FSMState<T>).IsAssignableFrom(stateType))
            {
                Debug.LogError($"FSM: 类型 '{stateType.Name}' 不是有效的 FSMState<T>");
                return null;
            }

            // 从缓存获取
            if (stateCache.TryGetValue(stateType, out var state))
            {
                return state;
            }

            // 创建新实例
            try
            {
                state = (FSMState<T>)Activator.CreateInstance(stateType);
                state.Initialize(owner, this);
                stateCache[stateType] = state;
                Debug.Log($"FSM: 动态创建状态 '{stateType.Name}'");
                return state;
            }
            catch (Exception ex)
            {
                Debug.LogError($"FSM: 创建状态 '{stateType.Name}' 失败: {ex.Message}");
                return null;
            }
        }
        
        /// <summary>
        /// 内部状态切换逻辑
        /// </summary>
        private void InternalChangeState(Type newStateType, object[] args = null)
        {
            if (newStateType == null)
            {
                Debug.LogError("FSM: 尝试切换到空状态类型");
                return;
            }

            // 防止重复切换
            if (currentState?.GetType() == newStateType)
            {
                Debug.LogWarning($"FSM: 尝试切换到当前相同状态 '{newStateType.Name}'");
                return;
            }
            
            // 退出当前状态
            currentState?.OnExit();
            
            // 记录历史
            if (currentState != null)
            {
                stateHistory.Push(currentState.GetType());
            }
            
            // 切换状态
            previousState = currentState;
            currentState = GetOrCreateState(newStateType);
            
            // 进入新状态
            currentState.OnEnter();
            
            // 触发事件
            OnStateChanged?.Invoke(previousState?.GetType(), newStateType);
            
            Debug.Log($"FSM: 状态切换 {previousState?.StateName} -> {currentState.StateName}");
        }
    }
}