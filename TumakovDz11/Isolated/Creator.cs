using System.Collections;

namespace TumakovDz11.Isolated
{
    public class Creator
    {
        private static Hashtable accounts = new Hashtable();

        private Creator() { }

        public static BankAccount CreateAccount() => Register(new BankAccount());
        public static BankAccount CreateAccount(decimal balance) => Register(new BankAccount(balance));
        public static BankAccount CreateAccount(AccountType type) => Register(new BankAccount(type));
        public static BankAccount CreateAccount(decimal balance, AccountType type) =>
            Register(new BankAccount(balance, type));

        private static BankAccount Register(BankAccount account)
        {
            accounts.Add(account.Number, account);
            return account;
        }

        public static bool RemoveAccount(int number)
        {
            if (!accounts.ContainsKey(number))
                return false;

            accounts.Remove(number);
            return true;
        }

        public static BankAccount? GetAccount(int number) =>
            accounts.ContainsKey(number) ? (BankAccount?)accounts[number] : null;

        public static int Count => accounts.Count;

        public static void PrintAll()
        {
            foreach (DictionaryEntry entry in accounts)
                Console.WriteLine(entry.Value);
        }
    }
}