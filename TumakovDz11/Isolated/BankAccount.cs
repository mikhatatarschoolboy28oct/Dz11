namespace TumakovDz11.Isolated
{
    public class BankAccount
    {
        private static int nextNumber = 1;

        public int Number { get; private set; }
        public decimal Balance { get; private set; }
        public AccountType Type { get; private set; }

        internal BankAccount() : this(0, AccountType.Current) { }
        internal BankAccount(decimal balance) : this(balance, AccountType.Current) { }
        internal BankAccount(AccountType type) : this(0, type) { }

        internal BankAccount(decimal balance, AccountType type)
        {
            Number = nextNumber++;
            Balance = balance;
            Type = type;
        }

        public override string ToString() =>
            $"Счёт №{Number}: баланс = {Balance}, тип = {Type}";
    }
}