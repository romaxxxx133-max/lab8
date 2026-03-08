namespace lab8
{
    public class BaconDecorator : BurgerDecorator
    {
        public BaconDecorator(BurgerComponent burger) : base(burger)
        {
        }

        public override string GetDescription()
        {
            return burger.GetDescription() + " + Бекон";
        }

        public override double GetCost()
        {
            return burger.GetCost() + 20;
        }
    }
}