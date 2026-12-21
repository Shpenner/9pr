namespace pr9.Classes
{
    public class LightKnight : Knight
    {
        public override void TakeDamage(int damage)
        {
            base.TakeDamage(damage * 3 / 4);
        }
    }
}
