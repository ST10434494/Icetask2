using System;

namespace GroceryApp
{
    // Abstract Class 1
    abstract class GItems
    {
        protected string[] groceryNames = { "Rice", "Oil", "Milk", "Bread", "Sugar" };
        protected double[] groceryPrices = { 5000, 2500, 1200, 300, 1500 };

        public abstract void DisplayGroceries();
        public abstract int FindItem(string itemName);
    }

    // Abstract Class 2
    abstract class CPurchase : GItems
    {
        public abstract double BuyGroceries();
    }

    // Sealed Class
    sealed class Discount : CPurchase
    {
        private const double discountRate = 0.10; // 10% discount

        public override void DisplayGroceries()
        {
            Console.WriteLine("Available Grocery Items:");
            for (int i = 0; i < groceryNames.Length; i++)
            {
                Console.WriteLine((i + 1) + ". " + groceryNames[i] + " - R" + groceryPrices[i]);
            }
        }

        public override int FindItem(string itemName)
        {
            for (int i = 0; i < groceryNames.Length; i++)
            {
                if (groceryNames[i].Equals(itemName, StringComparison.OrdinalIgnoreCase))
                {
                    return i;
                }
            }
            return -1;
        }

        public override double BuyGroceries()
        {
            double total = 0;
            string choice;

            do
            {
                Console.Write("\nEnter grocery item name to buy: ");
                string itemName = Console.ReadLine();

                int index = FindItem(itemName);

                if (index != -1)
                {
                    Console.Write("Enter quantity: ");
                    int quantity = Convert.ToInt32(Console.ReadLine());

                    double cost = groceryPrices[index] * quantity;
                    total += cost;

                    Console.WriteLine("Added: " + groceryNames[index] + " x " + quantity + " = R" + cost);
                }
                else
                {
                    Console.WriteLine("Item does not exist.");
                }

                Console.Write("Do you want to buy another item? (yes/no): ");
                choice = Console.ReadLine();

            } while (choice.Equals("yes", StringComparison.OrdinalIgnoreCase));

            return total;
        }

        public void ApplyDiscount(double total)
        {
            Console.WriteLine("\nTotal Purchase = R" + total);

            if (total > 10000)
            {
                double discountAmount = total * discountRate;
                double finalTotal = total - discountAmount;

                Console.WriteLine("Discount Applied = 10%");
                Console.WriteLine("Discount Amount = R" + discountAmount);
                Console.WriteLine("Final Total = R" + finalTotal);
            }
            else
            {
                Console.WriteLine("No discount applied.");
                Console.WriteLine("Final Total = R" + total);
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Discount purchase = new Discount();

            purchase.DisplayGroceries();
            double total = purchase.BuyGroceries();
            purchase.ApplyDiscount(total);

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}