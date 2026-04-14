using UnityEngine;
namespace JetInAir
{
    public class PersistentSingleton<T> : MonoBehaviour where T : Component
    {
        protected static T m_instance;

        public static bool HasInstance => m_instance != null;

        public static T Instance
        {
            get
            {
                if (m_instance == null)
                {
                    // 先尝试查找场景中已存在的实例
                    m_instance = FindObjectOfType<T>();
                
                    // 如果场景中确实没有，才创建新实例
                    if (m_instance == null)
                    {
                        GameObject go = new GameObject(typeof(T).Name);
                        m_instance = go.AddComponent<T>();
                        DontDestroyOnLoad(go);
                    }
                }
                return m_instance;
            }
        }

        protected virtual void Awake()
        {
            // 检查是否已有实例存在
            if (m_instance != null)
            {
                // 如果当前实例与已存在的实例不是同一个，说明是重复实例，销毁自身
                if (this as T != m_instance)
                {
                    Destroy(gameObject);
                    return;
                }
            }
            else
            {
                // 若不存在实例，则将当前实例设为单例，并标记为不销毁
                m_instance = this as T;
                if (transform == transform.root)
                {
                    DontDestroyOnLoad(gameObject);
                }
            }
        }
    }
}