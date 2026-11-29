
using System;
using System.Collections.Generic;

class Expense
{
    public string Category { get; set; }
    public double Amount { get; set; }

    public Expense(string category, double amount)
    {
        Category = category;
        Amount = amount;
    }
}

class ExpenseTracker
{
    static List<Expense> expenses = new List<Expense>();

    static void Main()
    {
        try
        {
            Console.Write("Enter expense category: ");
            string category = Console.ReadLine();

            Console.Write("Enter expense amount: ");
            double amount = Convert.ToDouble(Console.ReadLine());

            if (string.IsNullOrWhiteSpace(category))
                throw new Exception("Category cannot be empty.");

            if (amount <= 0)
                throw new Exception("Amount must be greater than zero.");

            expenses.Add(new Expense(category, amount));

            Console.WriteLine("\nExpense added successfully!");

            Console.WriteLine("\n--- Expense Details ---");
            double total = 0;

            foreach (Expense e in expenses)
            {
                Console.WriteLine(
                    "Category: " + e.Category +
                    ", Amount: Rs. " + e.Amount);

                total += e.Amount;
            }

            Console.WriteLine("Total Expenses: Rs. " + total);
        }
        catch (FormatException)
        {
            Console.WriteLine("Error: Please enter a valid number.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
        finally
        {
            Console.WriteLine("\nExpense tracking operation completed.");
        }
    }
}
