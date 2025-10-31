using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace inventory_system
{
    internal class Program
    {
        public List<string> MainProduct = new List<string>();
        public List<int> Stocks = new List<int>();
        public List<double> prices = new List<double>();
        public int count = 0;

        public void InventoryIntitilizer(string product, int stock, double price)
        {
            if(count < MainProduct.Count)
            {
                MainProduct[count] = product;
                Stocks[count] = stock;
                prices[count] = price;
                count++;
            }
            else
            {
                Console.WriteLine("The inventory is full");
            }
        }

        public void Priceadder(string product, double price)
        {
            for(int i = 0; i < count; i++)
            {
                if (MainProduct[i] != product) 
                { 
                    Console.WriteLine("Product not found");
                }
                else if (price <= 0)
                {
                    Console.WriteLine("Price cannot be added in Negetive please add valid price.");
                }
                else if (MainProduct[i] == product)
                {
                    prices[i] += price;
                    Console.WriteLine("Price updated successfully");
                }
                else
                {
                    Console.WriteLine("Invalid price.");
                }

            }
        }
        public void Stockadder(string product, int stock)
        {
            for (int i = 0; i < count; i++)
            {
                if (MainProduct[i] != product)
                {
                    Console.WriteLine("Product not found");
                }
                else if (stock <= 0)
                {
                    Console.WriteLine("Stock cannot be added in Negetive please add valid stock.");
                }
                else if (MainProduct[i] == product)
                {
                    Stocks[i] += stock;
                    Console.WriteLine("Stock updated successfully");
                }
                else
                {
                    Console.WriteLine("Invalid stock.");
                }
            }
        }
    }
}
