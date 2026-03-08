namespace lab8
{
    public class Burger : BurgerComponent
    {
        public override string GetDescription()
        {
            return "Бургер";
        }

        public override double GetCost()
        {
            return 50;
        }
    }
}