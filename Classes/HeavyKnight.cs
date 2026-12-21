namespace pr9.Classes
{
    public class HeavyKnight : Knight
    {
        public override void TakeDamage(int damage)
        {
            base.TakeDamage(damage / 2);
        }
    }
}
