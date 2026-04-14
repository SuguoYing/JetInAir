namespace JetInAir.Character
{
    public interface ICharacterController
    {
        public PlayerController playerController {get; set; }
        public void OnInit();
        public void OnUpdate();
        public void OnEnd();
    }
}
