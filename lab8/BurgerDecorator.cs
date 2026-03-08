namespace lab8
{
    public abstract class BurgerDecorator : BurgerComponent
    {
        protected BurgerComponent burger;

        public BurgerDecorator(BurgerComponent burger)
        {
            this.burger = burger;
        }
    }
}