using UnityEngine;

namespace JetInAir.Data
{
    [CreateAssetMenu(fileName = "(Enemy) EnemyDefine",menuName = "JetInAir/EnemyDefine")]
    public class EnemyDefine:ScriptableObject
    {
        public int id;
        public string name;
        public GameObject prefab;
        public int health;
        public int damage;
    }
}