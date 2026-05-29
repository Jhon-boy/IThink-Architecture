using System;

namespace IThink_Architecture.SolidPrinciples.Before
{
    public interface IAccountWorker
    {
        void OpenAccount(string customerName, string email, double initialDeposit);
        void CloseAccount(string accountNumber);
        void ApproveLoan(string accountNumber, double amount, int months);
        void RejectLoan(string accountNumber, string reason);
        void GenerateMonthlyStatement(string accountNumber);
        void GenerateAnnualTaxReport(string accountNumber);
        void SendPromotionalEmail(string accountNumber);
        void SendFraudAlert(string accountNumber);
        void ValidateAddress(string accountNumber, string address);
        void VerifyIdentity(string accountNumber, string documentId);
        void CalculateRiskScore(string accountNumber);
        void AuditAccount(string accountNumber);
    }

    public class Teller : IAccountWorker
    {
        public void OpenAccount(string customerName, string email, double initialDeposit)
        {
            Console.WriteLine($"Teller opens account for {customerName}");
        }

        public void CloseAccount(string accountNumber)
        {
            Console.WriteLine($"Teller closes account {accountNumber}");
        }

        public void ApproveLoan(string accountNumber, double amount, int months)
        {
            throw new NotImplementedException("Teller cannot approve loans");
        }

        public void RejectLoan(string accountNumber, string reason)
        {
            throw new NotImplementedException("Teller cannot reject loans");
        }

        public void GenerateMonthlyStatement(string accountNumber)
        {
            Console.WriteLine($"Teller prints monthly statement for {accountNumber}");
        }

        public void GenerateAnnualTaxReport(string accountNumber)
        {
            throw new NotImplementedException("Teller cannot generate tax reports");
        }

        public void SendPromotionalEmail(string accountNumber)
        {
            Console.WriteLine($"Teller sends promo email to {accountNumber}");
        }

        public void SendFraudAlert(string accountNumber)
        {
            throw new NotImplementedException("Teller cannot send fraud alerts");
        }

        public void ValidateAddress(string accountNumber, string address)
        {
            Console.WriteLine($"Teller validates address for {accountNumber}");
        }

        public void VerifyIdentity(string accountNumber, string documentId)
        {
            Console.WriteLine($"Teller verifies identity for {accountNumber}");
        }

        public void CalculateRiskScore(string accountNumber)
        {
            throw new NotImplementedException("Teller cannot calculate risk scores");
        }

        public void AuditAccount(string accountNumber)
        {
            throw new NotImplementedException("Teller cannot audit accounts");
        }
    }

    public class LoanOfficer : IAccountWorker
    {
        public void OpenAccount(string customerName, string email, double initialDeposit)
        {
            throw new NotImplementedException("Loan officer does not open accounts");
        }

        public void CloseAccount(string accountNumber)
        {
            throw new NotImplementedException("Loan officer does not close accounts");
        }

        public void ApproveLoan(string accountNumber, double amount, int months)
        {
            Console.WriteLine($"Loan officer approves loan of {amount:C} for {accountNumber}");
        }

        public void RejectLoan(string accountNumber, string reason)
        {
            Console.WriteLine($"Loan officer rejects loan for {accountNumber}: {reason}");
        }

        public void GenerateMonthlyStatement(string accountNumber)
        {
            throw new NotImplementedException("Loan officer does not generate statements");
        }

        public void GenerateAnnualTaxReport(string accountNumber)
        {
            throw new NotImplementedException("Loan officer does not generate tax reports");
        }

        public void SendPromotionalEmail(string accountNumber)
        {
            throw new NotImplementedException("Loan officer does not send emails");
        }

        public void SendFraudAlert(string accountNumber)
        {
            throw new NotImplementedException("Loan officer does not send fraud alerts");
        }

        public void ValidateAddress(string accountNumber, string address)
        {
            throw new NotImplementedException("Loan officer does not validate addresses");
        }

        public void VerifyIdentity(string accountNumber, string documentId)
        {
            Console.WriteLine($"Loan officer verifies identity for {accountNumber}");
        }

        public void CalculateRiskScore(string accountNumber)
        {
            Console.WriteLine($"Loan officer calculates risk score for {accountNumber}");
        }

        public void AuditAccount(string accountNumber)
        {
            throw new NotImplementedException("Loan officer does not audit accounts");
        }
    }

    public class ComplianceOfficer : IAccountWorker
    {
        public void OpenAccount(string customerName, string email, double initialDeposit)
        {
            throw new NotImplementedException("Compliance officer does not open accounts");
        }

        public void CloseAccount(string accountNumber)
        {
            throw new NotImplementedException("Compliance officer does not close accounts");
        }

        public void ApproveLoan(string accountNumber, double amount, int months)
        {
            throw new NotImplementedException("Compliance officer does not approve loans");
        }

        public void RejectLoan(string accountNumber, string reason)
        {
            throw new NotImplementedException("Compliance officer does not reject loans");
        }

        public void GenerateMonthlyStatement(string accountNumber)
        {
            throw new NotImplementedException("Compliance officer does not generate statements");
        }

        public void GenerateAnnualTaxReport(string accountNumber)
        {
            Console.WriteLine($"Compliance officer generates tax report for {accountNumber}");
        }

        public void SendPromotionalEmail(string accountNumber)
        {
            throw new NotImplementedException("Compliance officer does not send promotional emails");
        }

        public void SendFraudAlert(string accountNumber)
        {
            Console.WriteLine($"Compliance officer sends fraud alert for {accountNumber}");
        }

        public void ValidateAddress(string accountNumber, string address)
        {
            throw new NotImplementedException("Compliance officer does not validate addresses");
        }

        public void VerifyIdentity(string accountNumber, string documentId)
        {
            throw new NotImplementedException("Compliance officer does not verify identity");
        }

        public void CalculateRiskScore(string accountNumber)
        {
            Console.WriteLine($"Compliance officer calculates risk score for {accountNumber}");
        }

        public void AuditAccount(string accountNumber)
        {
            Console.WriteLine($"Compliance officer audits account {accountNumber}");
        }
    }
}
