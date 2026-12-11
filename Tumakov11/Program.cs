using System;
using Tumakov11.Enums;
using Tumakov11.Factories;
using Tumakov11.Models;

namespace Tumakov11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            int n1 = BankAccountFactory.CreateAccount();
            int n2 = BankAccountFactory.CreateAccount(1500);
            int n3 = BankAccountFactory.CreateAccount(AccountType.Savings);
            int n4 = BankAccountFactory.CreateAccount(30000, AccountType.Savings);

            Console.WriteLine("Создано счетов: " + BankAccountFactory.Count);
            Console.WriteLine(BankAccountFactory.GetAccount(n1));
            Console.WriteLine(BankAccountFactory.GetAccount(n2));
            Console.WriteLine(BankAccountFactory.GetAccount(n3));
            Console.WriteLine(BankAccountFactory.GetAccount(n4));

            Console.WriteLine();
            Console.WriteLine("Закрываем счёт №" + n2);
            bool closed = BankAccountFactory.CloseAccount(n2);
            Console.WriteLine("Закрыт: " + closed);
            Console.WriteLine("Осталось счетов: " + BankAccountFactory.Count);

            Console.WriteLine("Повторное закрытие: " + BankAccountFactory.CloseAccount(n2));

            BankAccount account = BankAccountFactory.GetAccount(n2);
            if (account == null)
            {
                Console.WriteLine("Счёт №" + n2 + " не найден");
            }
        }
    }
}