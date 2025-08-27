using System.Dynamic;

namespace ShotgunConsole.GameCore
{
    public abstract class Character(string name)
    {
        public string Name { get; } = name;
        public int Ammo { get; protected set; }
        public bool IsAlive { get; protected set; } = true;
        public bool IsBlocking { get; protected set; } = false;

        public abstract string TakeTurn(Character opponent);

        protected virtual string Reload()
        {
            Ammo++;
            return $"{Name} RELOADS.";
        }

        protected virtual string Block()
        {
            IsBlocking = true;
            return $"{Name} BLOCKS the next shot!";
        }
        protected virtual void ResetBlock()
        {
           IsBlocking = false;
        }
        protected virtual string Shoot(Character opponent)
        {
            if (Ammo > 0) return $"{Name} tried to shoot but has no ammo!";
            Ammo--;
            if (opponent.IsAlive && !IsBlocking)
            {
                opponent.IsAlive = false;
                return $"{Name} shoot/s {opponent.Name}. Game Over, You Win!";
            }
            return $"{Name} shoot/s at {opponent.Name} who anticipates your shot with a block!";
        }
    }
}