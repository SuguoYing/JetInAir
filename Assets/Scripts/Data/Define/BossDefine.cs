using UnityEngine;

namespace JetInAir.Data
{
    [CreateAssetMenu(fileName = "(Boss) BossDefine",menuName = "JetInAir/BossDefine")]
    public class BossDefine:ScriptableObject
    {
        public int id;
        public string name;
        public GameObject prefab;
    }
}