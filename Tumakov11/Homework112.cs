using BankLibrary;

namespace Tumakov11
{
    internal static class Homework112
    {
        public static void Run()
        {
            BankAccount a1 = Creator.CreateAccount();
            BankAccount a2 = Creator.CreateAccount(1500);
            BankAccount a3 = Creator.CreateAccount(AccountType.Savings);
            BankAccount a4 = Creator.CreateAccount(5000, AccountType.Savings);

            Creator.PrintAll();
            Console.WriteLine($"Всего счетов: {Creator.Count}");

            Console.WriteLine($"Удаление №{a2.Number}: {Creator.RemoveAccount(a2.Number)}");
            Console.WriteLine($"Повторное удаление: {Creator.RemoveAccount(a2.Number)}");
            Console.WriteLine($"Осталось: {Creator.Count}");
        }
    }
}