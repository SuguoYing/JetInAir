using UnityEngine;

namespace JetInAir.Character
{
    public enum DamageType
    {
        General,
        Bullet,
        Missile,
    }
    [System.Serializable]
    public class Damage
    {
        public int Amount { get; private set; }
        public DamageType DamageType{ get; private set; }
        public Vector3 Position { get; private set; }

        public Damage(int amountToApply)
        {
            Amount = amountToApply;
            DamageType = DamageType.General;
            Position = Vector3.zero;
        }
        public Damage(int amountToApply, DamageType damageType, Vector3 position)
        {
            Amount = amountToApply;
            DamageType = damageType;
            Position = position;
        }
    }
}