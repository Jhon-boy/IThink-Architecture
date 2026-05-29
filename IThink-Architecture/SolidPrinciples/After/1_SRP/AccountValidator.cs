namespace IThink_Architecture.SolidPrinciples.After._1_SRP
{
    public class AccountValidator
    {
        /// <summary>Validates account opening data.</summary>
        /// <param name="customerName">The customer name to validate.</param>
        /// <param name="email">The email address to validate.</param>
        /// <param name="accountType">The account type to validate against minimum deposit rules.</param>
        /// <param name="initialDeposit">The initial deposit amount to validate.</param>
        /// <exception cref="ArgumentException">Thrown when any validation rule fails.</exception>
        public void Validate(string customerName, string email, string accountType, double initialDeposit)
        {
            if (string.IsNullOrWhiteSpace(customerName))
                throw new ArgumentException("Customer name is required", nameof(customerName));

            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email is required", nameof(email));

            if (initialDeposit < 0)
                throw new ArgumentException("Initial deposit cannot be negative", nameof(initialDeposit));

            if (accountType == "Checking" && initialDeposit < 100)
                throw new ArgumentException("Checking account requires minimum $100 deposit", nameof(initialDeposit));

            if (accountType == "Savings" && initialDeposit < 50)
                throw new ArgumentException("Savings account requires minimum $50 deposit", nameof(initialDeposit));
        }

        /// <summary>Validates transfer data between two accounts.</summary>
        /// <param name="fromAccountNumber">Source account number to validate.</param>
        /// <param name="toAccountNumber">Destination account number to validate.</param>
        /// <param name="amount">Transfer amount to validate.</param>
        /// <exception cref="ArgumentException">Thrown when any validation rule fails.</exception>
        public void ValidateTransfer(string fromAccountNumber, string toAccountNumber, double amount)
        {
            if (string.IsNullOrWhiteSpace(fromAccountNumber))
                throw new ArgumentException("Source account number is required", nameof(fromAccountNumber));

            if (string.IsNullOrWhiteSpace(toAccountNumber))
                throw new ArgumentException("Destination account number is required", nameof(toAccountNumber));

            if (amount <= 0)
                throw new ArgumentException("Transfer amount must be positive", nameof(amount));
        }
    }
}
