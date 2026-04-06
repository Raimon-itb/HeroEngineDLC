namespace HeroEngine.Combat
{
    public interface ICombatant
    {
        string Name { get; }
        int CurrentHP { get; }
        bool IsAlive { get; }

        int GetInitiative();
        int Attack();
        void ReceiveDamage(int damage);
    }
}