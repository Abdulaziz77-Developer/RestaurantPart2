using Restaurant_Part_2.Enums;
using Restaurant_Part_2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant_Part_2.Business_Logic
{
    public class Server
    {
        public MenuItems[][]? menuItems;
        private Cook cook = new Cook();
        public int currentclient = 0;
        private int eggCount = 0;
        private int chickenCount = 0;
        public void ReceiveRequest(int eggCount, int chickenCount,MenuItems item)
        {
            int index = 0;
            if (menuItems?.Length < 9 || menuItems is null)
            {
                Array.Resize(ref menuItems, currentclient + 1);
                int total = eggCount + chickenCount + 1;
                Array.Resize(ref menuItems[currentclient], total);
                for (int i = 0; i < eggCount; i++)
                {
                    menuItems[currentclient][index++] = MenuItems.Egg;
                }
                for (int i = 0; i < chickenCount; i++)
                {
                    menuItems[currentclient][index++] = MenuItems.Chicken;
                }
                menuItems[currentclient][index] = item;
                currentclient++;
            }
            else
            {
                throw new Exception("One table for 8 person we are cannot give more person");
            }
        }
        public void SendToCook()
        {
            if (menuItems is null)
            {
                throw new Exception("I am  any can't give the order ");
            }
            eggCount = 0;
            chickenCount = 0;
            for (int i = 0; i < menuItems?.Length; i++)
            {
                for (int j = 0; j < menuItems[i].Length; j++)
                {
                    if (menuItems[i][j] is MenuItems.Egg)
                    {
                        eggCount++;
                    }
                    else if(menuItems[i][j] is MenuItems.Chicken)
                    {
                        chickenCount++;
                    }
                }
            }
            cook.GetMenuItems(chickenCount, MenuItems.Chicken);
            cook.PrepareFood();
            cook.GetMenuItems(eggCount, MenuItems.Egg);
            cook.PrepareFood();
        }
        public string[] ServeToCustomer()
        {
           
            string? drink ="";
            string[] results = { };
            eggCount = 0;
            chickenCount = 0;
            if (menuItems is null)
            {
                throw new Exception("I havent anyone order ");
            }
            for (int i = 0; i < menuItems?.Length; i++)
            {
                for (int j = 0; j < menuItems[i].Length; j++)
                {
                    
                    switch (menuItems[i][j]) 
                    {
                        case MenuItems.Chicken: chickenCount++;break;
                        case MenuItems.Egg: eggCount++;break;
                        case MenuItems.Coffee: drink=MenuItems.Coffee.ToString(); break;
                        case MenuItems.Tea: drink=MenuItems.Tea.ToString(); break;
                        case MenuItems.Fanta: drink = MenuItems.Fanta.ToString();break;
                        case MenuItems.Cola: drink=MenuItems.Cola.ToString();break;
                        case MenuItems.NoDrink: drink=MenuItems.NoDrink.ToString();break;
                        default: throw new Exception("we are do not have its  famous type drinks");
                    }
                }
                Array.Resize(ref results, i + 1);
                results[i] = $"Customer {i + 1} is served {chickenCount} chicken, {eggCount} egg , {(string.IsNullOrWhiteSpace(drink) ? "No Drink" : drink)}";
            }
            menuItems = null;
            currentclient = 0;
            return results;
        }
    }
}
