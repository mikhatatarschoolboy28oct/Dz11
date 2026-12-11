using TumakovDz11.Isolated;

BankAccount a1 = Creator.CreateAccount();
BankAccount a2 = Creator.CreateAccount(1500);
BankAccount a3 = Creator.CreateAccount(AccountType.Savings);
BankAccount a4 = Creator.CreateAccount(5000, AccountType.Savings);

Console.WriteLine("Все счета:");
Creator.PrintAll();
Console.WriteLine($"Всего счетов: {Creator.Count}\n");

Console.WriteLine($"Удаление счёта №{a2.Number}: {Creator.RemoveAccount(a2.Number)}");
Console.WriteLine($"Повторное удаление №{a2.Number}: {Creator.RemoveAccount(a2.Number)}");
Console.WriteLine($"Удаление несуществующего №99: {Creator.RemoveAccount(99)}");
Console.WriteLine($"Осталось счетов: {Creator.Count}\n");

Creator.PrintAll();