using System;

namespace CreditEvaluation
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter the number of customers: ");
            int n = int.Parse(Console.ReadLine());

            for (int i = 1; i <= n; i++)
            {
                Console.WriteLine("\nCustomer " + i);

                Console.Write("Enter credit limit: ");
                double creditLimit = double.Parse(Console.ReadLine());

                Console.Write("Enter item price: ");
                double price = double.Parse(Console.ReadLine());

                bool purchaseComplete = false;

                while (!purchaseComplete)
                {
                    Console.Write("Enter quantity: ");
                    int quantity = int.Parse(Console.ReadLine());

                    double totalValue = price * quantity;

                    if (totalValue > creditLimit)
                    {
                        Console.WriteLine("Sorry you cannot purchase goods worthy such a value on credit");
                    }
                    else
                    {
                        Console.WriteLine("Thank You for purchasing from us");
                        Console.WriteLine("Value of purchase: " + totalValue);
                        purchaseComplete = true;
                    }
                }
            }
        }
    }
}