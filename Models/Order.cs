using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant_Part_2.Models
{
    public class Order
    {
        private int quantity;
        public Order(int _quantity)
        {
            this.quantity = _quantity;
        }
        public int GetQuantity()
        {
            return this.quantity;
        }
        public void SubtractQuantity()
        {

        }
        public void Cook()
        {

        }
    }
}
