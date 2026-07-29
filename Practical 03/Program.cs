using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Practical_03
{
    class Expense
    {

        public int EID;
        public string Category;
        public double Amount;
        public string PaymentMode;
        public DateTime Date;

        public void AddExpense()
        {
            Console.WriteLine();
            Console.WriteLine("---------- Add Expense ----------");

            Console.Write("Enter Expense ID          : ");
            EID = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Expense Category    : ");
            Category = Console.ReadLine();

            Console.Write("Enter Expense Amount      : ");
            Amount = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter Payment Mode        : ");
            PaymentMode = Console.ReadLine();

            Date = DateTime.Now;

        }

        public void DisplayExpense()
        {
            Console.WriteLine();
            Console.WriteLine("----------------------------------------");
            Console.WriteLine("           Expense Details");
            Console.WriteLine("----------------------------------------");
            Console.WriteLine("Expense ID         : " + EID);
            Console.WriteLine("Category           : " + Category);
            Console.WriteLine("Amount             : " + Amount);
            Console.WriteLine("Payment Mode       : " + PaymentMode);
            Console.WriteLine("Date               : " + Date);
            Console.WriteLine("----------------------------------------");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Expense> ex = new List<Expense>();

            try
            {
                int choice;

                do
                {
                    Console.WriteLine("----------------------------------------");
                    Console.WriteLine("         Expense Management System");
                    Console.WriteLine("----------------------------------------");
                    Console.WriteLine("1. Add Expenses");
                    Console.WriteLine("2. View All Expenses");
                    Console.WriteLine("3. View Total Expenses");
                    Console.WriteLine("4. Exit");
                    Console.WriteLine("----------------------------------------");
                    Console.Write("Enter Your Choice : ");
                    choice = Convert.ToInt32(Console.ReadLine());

                    switch (choice)
                    {
                        case 1:
                            try
                            {
                                Expense e = new Expense();

                                e.AddExpense();

                                ex.Add(e);
                            }
                            catch (FormatException)
                            {
                                Console.WriteLine("Invalid input. Try again.");
                            }
                            catch (Exception ex1)
                            {
                                Console.WriteLine(ex1.Message);
                            }
                            break;
                        case 2:
                            try
                            {
                                Expense e1 = new Expense();
                                foreach (Expense i in ex)
                                {
                                    i.DisplayExpense();
                                }
                            }
                            catch (Exception ex1)
                            {
                                Console.WriteLine(ex1.Message);
                            }
                            break;
                        case 3:
                            try
                            {
                                Expense e2 = new Expense();
                                double total = 0;
                                foreach (Expense i in ex)
                                {

                                    total = total + i.Amount;
                                }
                                Console.WriteLine();
                                Console.WriteLine("----------------------------------------");
                                Console.WriteLine("Total Expense Amount : " + total);
                                Console.WriteLine("----------------------------------------");
                            }
                            catch (Exception ex1)
                            {
                                Console.WriteLine(ex1.Message);
                            }
                            break;
                        case 4:
                            return;
                    }
                } while (true);
            }
            catch (Exception ex1)
            {
                Console.WriteLine(ex1.Message);
            }
            finally
            {
                Console.WriteLine();
                Console.WriteLine("Program Ended Successfully.");
            }
        }
    }
}