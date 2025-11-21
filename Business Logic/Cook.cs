using Restaurant_Part_2.Enums;
using Restaurant_Part_2.Models;

namespace Restaurant_Part_2.Business_Logic
{
    public class Cook
    {
        Order? order;
        public void GetMenuItems(int countOrder ,MenuItems item)
        {
            if (item == MenuItems.Egg)
            {
                order = new EggOrder(countOrder);
                
            }
            else if(item == MenuItems.Chicken)
            {
                order = new ChickenOrder(countOrder);
            }
            else
            {
                throw new Exception("Does not famous type the order ");
            }
        }
         public void PrepareFood()
         {
            if (order is null )
            {
                throw new ArgumentNullException("The Orders is null");
            }
            if (order is EggOrder)
            {
                ((EggOrder)order).Discard();
                ((EggOrder)order).Crack();
            }
            else
            {
                ((ChickenOrder)order).Cutup();
            }
            order.SubtractQuantity();
            order.Cook();
         }
    }
}