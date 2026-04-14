using JetInAir.Data; 
using UnityEngine;

namespace JetInAir.Character
{
    public sealed class PlayerAbilityManager : MonoBehaviour
    {
        public AbilitySettings abilitySettings;
        [Header("当前技能")]
        public AbilityBase curOrdinary;
        public AbilityBase curCharge;
        [Header("技能配置")]
        public OrdinaryAbilityType curOrdinaryType = OrdinaryAbilityType.TrackingMissile;
        public ChargeAbilityType curChargeType = ChargeAbilityType.EnergyLaser;
        [Header("发射点")]
        public Transform fireOrigin;
        private void Awake()
        {
            InitializeAbilities();
        }

        // 技能配置
        public void ConfigureAbility()
        {
            
        }
        private void InitializeAbilities()
        {
            // 初始化普通技能
            SwitchOrdinaryAbility(curOrdinaryType);
            
            // 初始化蓄力技能
            SwitchChargeAbility(curChargeType);
        }

        public void Update()
        {
            curOrdinary?.UpdateAbility();
            curCharge?.UpdateAbility();
        }

        /// <summary>
        /// 切换普通技能（Q键）
        /// </summary>
        public void SwitchOrdinaryAbility(OrdinaryAbilityType abilityType)
        {
            var ability = GetOrdinaryAbility(abilityType);
            if (ability == null) return;
            if (curOrdinary != null)
            {
                curOrdinary.OnEnd();
                Destroy(curOrdinary.gameObject);
            }
            curOrdinary = ability;
            curOrdinary.OnStart();
            curOrdinaryType = abilityType;
        }

        /// <summary>
        /// 切换蓄力技能（E键）
        /// </summary>
        public void SwitchChargeAbility(ChargeAbilityType abilityType)
        {
            
            var ability = GetChargeAbility(abilityType);
            if(ability == null) return;
            if (curCharge != null)
            {
                curCharge.OnEnd();
                Destroy(curCharge.gameObject);
            }
            curCharge = ability;
            curCharge.OnStart();
            curChargeType = abilityType;
        }

        /// <summary>
        /// 创建普通技能实例
        /// </summary>
        private AbilityBase GetOrdinaryAbility(OrdinaryAbilityType abilityType)
        {
            var abilityPrefab = abilitySettings.GetOrdinaryPrefab(abilityType);

            if (abilityPrefab == null)
            {
                Debug.Log($"{abilityType} is null");
                return null;
            }
            var abilityObject =  Instantiate(abilityPrefab, transform);
            return abilityObject.TryGetComponent<AbilityBase>(out var abilityBase) ? abilityBase : null;
        }

        /// <summary>
        /// 创建蓄力技能实例
        /// </summary>
        private AbilityBase GetChargeAbility(ChargeAbilityType abilityType)
        {
            var abilityPrefab = abilitySettings.GetChargePrefab(abilityType);

            if (abilityPrefab == null)
            {
                Debug.Log($"{abilityType} is null");
                return null;
            }
            var abilityObject =  Instantiate(abilityPrefab, transform);
            return abilityObject.TryGetComponent<AbilityBase>(out var abilityBase) ? abilityBase : null;
        }

        private void OnDestroy()
        {
            curOrdinary?.OnEnd();
            curCharge?.OnEnd();
        }
    }
}