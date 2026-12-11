namespace BankLibrary
{
    public class BankAccount
    {
        private static int nextNumber = 1;

        public int Number { get; private set; }
        public decimal Balance { get; private set; }
        public AccountType Type { get; private set; }

        internal BankAccount() : this(0, AccountType.Current)
        {
        }

        internal BankAccount(decimal balance) : this(balance, AccountType.Current)
        {
        }

        internal BankAccount(AccountType type) : this(0, type)
        {
        }

        internal BankAccount(decimal balance, AccountType type)
        {
            Number = nextNumber;
            nextNumber++;
            Balance = balance;
            Type = type;
        }

        public void Deposit(decimal amount)
        {
            Balance = Balance + amount;
        }

        public bool Withdraw(decimal amount)
        {
            if (amount > Balance)
            {
                return false;
            }
            Balance = Balance - amount;
            return true;
        }

        public override string ToString()
        {
            return "Счёт №" + Number + ", тип: " + Type + ", баланс: " + Balance;
        }

        public static bool operator ==(BankAccount? a, BankAccount? b)
        {
            if (ReferenceEquals(a, b)) return true;
            if (a is null || b is null) return false;
            return a.Balance == b.Balance && a.Type == b.Type;
        }

        public static bool operator !=(BankAccount? a, BankAccount? b) => !(a == b);

        public override bool Equals(object? obj) => obj is BankAccount other && this == other;

        public override int GetHashCode() => HashCode.Combine(Balance, Type);
    }
}