using Restaurant_Part_2.Business_Logic;
using Restaurant_Part_2.Enums;

namespace Restaurant_Part_2
{
    public partial class Form1 : Form
    {
        string[] _drinks;
        private Server server = new Server();
        public Form1()
        {
            InitializeComponent();
            _drinks = new string[]{
                MenuItems.Cola.ToString(),
            MenuItems.Tea.ToString(), MenuItems.Fanta.ToString(),
            MenuItems.Coffee.ToString() };
            ;
            foreach (var item in _drinks)
            {
                drinks.Items.Add(item);
            }
            NewRequest.Text = "Receive this request from a Customer";

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void NewRequest_Click(object sender, EventArgs e)
        {
            if (!(int.TryParse(amountChicken.Text, out int _amountChicken)))
            {
                MessageBox.Show("Please enter valid number for Chicken");
                amountChicken.Clear();
                return; 
            }
            if (!(int.TryParse(amountEgg.Text, out int _amountEgg)))
            {
                MessageBox.Show("Please enter valid number for Egg");
                amountEgg.Clear();
                return; 
            }
            if (drinks.SelectedItem is null)
            {
                drinks.SelectedItem = MenuItems.NoDrink.ToString();
            }

            _amountChicken = int.Parse(amountChicken.Text);
            _amountEgg = int.Parse(amountEgg.Text);
            var drink = drinks.SelectedItem.ToString();

            
            if (Enum.TryParse(drink, out MenuItems selectedDrink))
            {
                server.ReceiveRequest(_amountEgg, _amountChicken, selectedDrink);
            }
            else
            {
                MessageBox.Show("Invalid drink selection.");
            }
            amountChicken.Text = string.Empty;
            amountEgg.Text = string.Empty;
        }

        private void SendToCook_Click(object sender, EventArgs e)
        {
            try
            {
                server.SendToCook();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void ServeFoodToCustomer_Click(object sender, EventArgs e)
        {
            try
            {
                var foods = server.ServeToCustomer();
                orderList.Items.Clear();
                foreach (var item in foods)
                {
                    orderList.Items.Add(item);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
