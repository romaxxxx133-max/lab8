using System;
using System.Windows.Forms;

namespace lab8
{
    public partial class Form1 : Form
    {
        private BurgerComponent burger;

        public Form1()
        {
            InitializeComponent();
            burger = new Burger();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            UpdateInfo();
        }

        private void btnCheese_Click(object sender, EventArgs e)
        {
            burger = new CheeseDecorator(burger);
            UpdateInfo();
        }

        private void btnBacon_Click(object sender, EventArgs e)
        {
            burger = new BaconDecorator(burger);
            UpdateInfo();
        }

        private void btnSauce_Click(object sender, EventArgs e)
        {
            burger = new SauceDecorator(burger);
            UpdateInfo();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            burger = new Burger();
            UpdateInfo();
        }

        private void UpdateInfo()
        {
            txtDescription.Text = burger.GetDescription();
            txtCost.Text = burger.GetCost().ToString() + " грн";
        }
    }
}