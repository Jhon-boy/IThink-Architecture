using IThink_Architecture.SolidPrinciples.After._1_SRP;

namespace IThink_Architecture.SolidPrinciples.After
{
    public class AccountService
    {
        private readonly IAccountNotification _accountNotification;
        private readonly IAccountRepository _accountRepository;
        private readonly IAccountReport _accountReport;
        private readonly ITransferService _transferService;
        private readonly ILoggerApp _logger;
        private readonly AccountValidator _validator;

        /// <summary>Initializes a new instance of the <see cref="AccountService"/> class.</summary>
        /// <param name="accountNotification">Service for sending account notifications.</param>
        /// <param name="accountRepository">Repository for account data persistence.</param>
        /// <param name="accountReport">Service for generating account reports.</param>
        /// <param name="transferService">Service for processing money transfers.</param>
        /// <param name="logger">Service for logging application events.</param>
        /// <param name="validator">Validator for account and transfer data.</param>
        public AccountService(
            IAccountNotification accountNotification,
            IAccountRepository accountRepository,
            IAccountReport accountReport,
            ITransferService transferService,
            ILoggerApp logger,
            AccountValidator validator)
        {
            _accountNotification = accountNotification;
            _accountRepository = accountRepository;
            _accountReport = accountReport;
            _transferService = transferService;
            _logger = logger;
            _validator = validator;
        }

        /// <summary>Opens a new bank account for a customer after validation and persists it.</summary>
        /// <param name="customerName">Full name of the customer.</param>
        /// <param name="email">Email address for account notifications.</param>
        /// <param name="accountType">Type of account (Checking, Savings).</param>
        /// <param name="initialDeposit">Initial deposit amount.</param>
        public void OpenAccount(string customerName, string email, string accountType, double initialDeposit)
        {
            try
            {
                _validator.Validate(customerName, email, accountType, initialDeposit);
                _accountRepository.OpenAccount(customerName, email, accountType, initialDeposit);
                _accountNotification.SendNotificationEmail(email, "Account Opened", $"Your account has been opened.");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error opening account for {customerName}: {ex.Message}", ex);
                throw;
            }
        }

        /// <summary>Generates a monthly report with all account balances and transactions.</summary>
        public void GenerateMonthlyReport()
        {
            _accountReport.GenerateMonthlyReport();
        }

        /// <summary>Transfers an amount between two accounts after validation.</summary>
        /// <param name="fromAccountNumber">Source account number.</param>
        /// <param name="toAccountNumber">Destination account number.</param>
        /// <param name="amount">Amount to transfer.</param>
        public void Transfer(string fromAccountNumber, string toAccountNumber, double amount)
        {
            try
            {
                _validator.ValidateTransfer(fromAccountNumber, toAccountNumber, amount);
                _transferService.Transfer(fromAccountNumber, toAccountNumber, amount);
                _accountNotification.SendNotificationEmail(
                    fromAccountNumber,
                    "Money Transferred",
                    $"You have transferred {amount} to account {toAccountNumber}.");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error transferring from {fromAccountNumber} to {toAccountNumber}: {ex.Message}", ex);
                throw;
            }
        }
    }
}
