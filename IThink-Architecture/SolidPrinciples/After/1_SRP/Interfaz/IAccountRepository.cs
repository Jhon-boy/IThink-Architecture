namespace IThink_Architecture.SolidPrinciples.After._1_SRP
{
    public interface IAccountRepository
    {
        /// <summary>Gets the current balance of the specified account.</summary>
        /// <param name="accountNumber">The account number.</param>
        /// <returns>The current balance.</returns>
        double GetBalance(string accountNumber);

        /// <summary>Updates the balance of the specified account.</summary>
        /// <param name="accountNumber">The account number.</param>
        /// <param name="newBalance">The new balance value.</param>
        void UpdateBalance(string accountNumber, double newBalance);

        /// <summary>Persists a new account record.</summary>
        /// <param name="customerName">Full name of the customer.</param>
        /// <param name="email">Email address of the customer.</param>
        /// <param name="accountType">Type of account (Checking, Savings).</param>
        /// <param name="initialDeposit">Initial deposit amount.</param>
        void OpenAccount(string customerName, string email, string accountType, double initialDeposit);
    }
}
