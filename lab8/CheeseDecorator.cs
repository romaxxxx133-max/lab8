namespace lab8
{
    public class CheeseDecorator : BurgerDecorator
    {
        public CheeseDecorator(BurgerComponent burger) : base(burger)
        {
        }

        public override string GetDescription()
        {
            return burger.GetDescription() + " + Сир";
        }

        public override double GetCost()
        {
            return burger.GetCost() + 15;
        }
    }
}