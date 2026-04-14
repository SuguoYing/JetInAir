using System.Collections.Generic;
using JetInAir.Character;
using UnityEngine;
namespace JetInAir.Data
{
    [CreateAssetMenu(fileName = "AbilitySettings", menuName = "JetInAir/AbilitySettings")]
    public class AbilitySettings : ScriptableObject
    {
        // 使用 List 代替 Dictionary（标准 Unity 支持）
        [System.Serializable]
        public struct AbilityEntry
        {
            public OrdinaryAbilityType type;
            public GameObject prefab;
        }
    
        [System.Serializable]
        public struct ChargeAbilityEntry
        {
            public ChargeAbilityType type;
            public GameObject prefab;
        }
    
        public List<AbilityEntry> ordinaryAbilities = new();
        public List<ChargeAbilityEntry> chargeAbilities = new();
    
        // 提供字典式访问方法
        public GameObject GetOrdinaryPrefab(OrdinaryAbilityType type)
        {
            var entry = ordinaryAbilities.Find(e => e.type == type);
            return entry.prefab;
        }
        public GameObject GetChargePrefab(ChargeAbilityType type)
        {
            var entry = chargeAbilities.Find(e => e.type == type);
            return entry.prefab;
        }
    }
}