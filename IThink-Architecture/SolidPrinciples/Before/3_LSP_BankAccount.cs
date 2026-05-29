using System;

namespace IThink_Architecture.SolidPrinciples.Before
{
    public class BankAccount
    {
        public string AccountNumber { get; set; }
        public string CustomerName { get; set; }
        public double Balance { get; protected set; }

        public BankAccount(string accountNumber, string customerName, double initialBalance)
        {
            AccountNumber = accountNumber;
            CustomerName = customerName;
            Balance = initialBalance;
        }

        public virtual void Withdraw(double amount)
        {
            if (amount <= 0)
                throw new Exception("Withdrawal amount must be positive");

            if (amount > Balance)
                throw new Exception("Insufficient funds");

            Balance -= amount;
            Console.WriteLine($"Withdrew {amount:C}. New balance: {Balance:C}");
        }

        public virtual void Deposit(double amount)
        {
            if (amount <= 0)
                throw new Exception("Deposit amount must be positive");

            Balance += amount;
            Console.WriteLine($"Deposited {amount:C}. New balance: {Balance:C}");
        }

        public virtual double CalculateMonthlyInterest()
        {
            return Balance * 0.01;
        }
    }

    public class SavingsAccount : BankAccount
    {
        public SavingsAccount(string accountNumber, string customerName, double initialBalance)
            : base(accountNumber, customerName, initialBalance)
        {
        }

        public override void Withdraw(double amount)
        {
            if (amount <= 0)
                throw new Exception("Withdrawal amount must be positive");

            if (amount > Balance)
                throw new Exception("Insufficient funds");

            if (amount > 5000)
                throw new Exception("Savings account daily withdrawal limit is $5,000");

            Balance -= amount;
            Console.WriteLine($"Withdrew {amount:C} from savings. New balance: {Balance:C}");
        }

        public override double CalculateMonthlyInterest()
        {
            return Balance * 0.03;
        }
    }

    public class CheckingAccount : BankAccount
    {
        private const double OverdraftLimit = 1000;

        public CheckingAccount(string accountNumber, string customerName, double initialBalance)
            : base(accountNumber, customerName, initialBalance)
        {
        }

        public override void Withdraw(double amount)
        {
            if (amount <= 0)
                throw new Exception("Withdrawal amount must be positive");

            if (amount > Balance + OverdraftLimit)
                throw new Exception("Overdraft limit exceeded");

            Balance -= amount;
            Console.WriteLine($"Withdrew {amount:C} from checking. New balance: {Balance:C}");
        }

        public override double CalculateMonthlyInterest()
        {
            return 0;
        }
    }

    public class FixedDepositAccount : BankAccount
    {
        private readonly DateTime _maturityDate;

        public FixedDepositAccount(string accountNumber, string customerName, double initialBalance, int months)
            : base(accountNumber, customerName, initialBalance)
        {
            _maturityDate = DateTime.Now.AddMonths(months);
        }

        public override void Withdraw(double amount)
        {
            if (DateTime.Now < _maturityDate)
                throw new Exception("Cannot withdraw from Fixed Deposit before maturity date");

            base.Withdraw(amount);
        }

        public override double CalculateMonthlyInterest()
        {
            return Balance * 0.05;
        }
    }
}
