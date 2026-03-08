namespace lab8
{
    public class SauceDecorator : BurgerDecorator
    {
        public SauceDecorator(BurgerComponent burger) : base(burger)
        {
        }

        public override string GetDescription()
        {
            return burger.GetDescription() + " + Соус";
        }

        public override double GetCost()
        {
            return burger.GetCost() + 10;
        }
    }
}