using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("===== CTU SIMPLE ATM SYSTEM =====");
        Console.WriteLine("HI , WHAT IS YOUR NAME?");
        string name = Console.ReadLine();

        Console.WriteLine($"\nWELCOME {name.ToUpper()}!");

        Console.Write("Enter account balance: ");
        double balance = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter withdrawal amount: ");
        double withdrawal = Convert.ToDouble(Console.ReadLine());

        if (withdrawal <= balance)
        {
            balance -= withdrawal;

            Console.WriteLine("\nWithdrawal successful!");
            Console.WriteLine($"Updated Balance: {balance:N2}");
            Console.WriteLine($"Transaction Time: {DateTime.Now:dd MMM yyyy HH:mm:ss}");
        }
        else
        {
            Console.WriteLine("\nWithdrawal failed!");
            Console.WriteLine("Insufficient funds.");
        }
    }
}
