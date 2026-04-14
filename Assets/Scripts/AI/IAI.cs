namespace JetInAir.Character
{
    public interface IAI:IDamageReceiver,IPoolObject
    {
        public bool Activate { get; set; }
        public void Init();
    }
}