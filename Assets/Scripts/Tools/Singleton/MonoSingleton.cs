using UnityEngine;
namespace JetInAir
{
    public class MonoSingleton<T>:MonoBehaviour where T:Component
    {
        private static T m_instance;

        public static bool HasInstance => m_instance != null;

        public static T GetInstance() => Instance;
        public static T Instance
        {
            get
            {
                if (m_instance == null)
                {
                    m_instance = FindObjectOfType<T>();
                    if (m_instance == null)
                    {
                        GameObject go = new GameObject(typeof(T).Name + "_AutoCreate");
                        m_instance = go.AddComponent<T>();
                    }
                }
                return m_instance;
            }
        }
        protected virtual void Awake()
        {
            m_instance = this as T;
        }
    }
}