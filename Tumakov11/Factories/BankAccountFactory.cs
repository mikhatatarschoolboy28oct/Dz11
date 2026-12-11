using System.Collections;
using Tumakov11.Enums;
using Tumakov11.Models;

namespace Tumakov11.Factories
{
    internal static class BankAccountFactory
    {
        private static Hashtable accounts = new Hashtable();

        public static int CreateAccount()
        {
            BankAccount account = new BankAccount();
            return Register(account);
        }

        public static int CreateAccount(decimal balance)
        {
            BankAccount account = new BankAccount(balance);
            return Register(account);
        }

        public static int CreateAccount(AccountType type)
        {
            BankAccount account = new BankAccount(type);
            return Register(account);
        }

        public static int CreateAccount(decimal balance, AccountType type)
        {
            BankAccount account = new BankAccount(balance, type);
            return Register(account);
        }

        public static bool CloseAccount(int number)
        {
            if (accounts.ContainsKey(number))
            {
                accounts.Remove(number);
                return true;
            }
            return false;
        }

        public static BankAccount GetAccount(int number)
        {
            return (BankAccount)accounts[number];
        }

        public static int Count
        {
            get { return accounts.Count; }
        }

        private static int Register(BankAccount account)
        {
            accounts.Add(account.Number, account);
            return account.Number;
        }
    }
}