namespace ShotgunConsole.GameCore
{
    public class HumanPlayer : Character
    {
        public HumanPlayer(string name) : base(name) { }
        public override string TakeTurn(Character opponent)
        {

            ResetBlock();
            Console.WriteLine("Choose your Move: [ Reload / Shoot / Block]");
            string? move = Console.ReadLine()?.ToLower();
            return move switch
            {
                "shoot" => Shoot(opponent),
                "reload" => Reload(),
                "block" => Block(),
                _=> $"{Name} wastes a turn..."
            };
        }
    }
}