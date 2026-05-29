namespace IThink_Architecture.SolidPrinciples.After._1_SRP
{
    public interface ITransferService
    {
        /// <summary>Transfers an amount between two accounts.</summary>
        /// <param name="fromAccountNumber">Source account number.</param>
        /// <param name="toAccountNumber">Destination account number.</param>
        /// <param name="amount">Amount to transfer.</param>
        /// <exception cref="InvalidOperationException">Thrown when balance is insufficient or account not found.</exception>
        void Transfer(string fromAccountNumber, string toAccountNumber, double amount);
    }
}