using System;

namespace IThink_Architecture.SolidPrinciples.Before
{
    public class LoanCalculator
    {
        public double CalculateInterest(string loanType, double amount, int months)
        {
            if (loanType == "Personal")
            {
                double rate;
                if (months <= 12)
                    rate = 0.15;
                else if (months <= 24)
                    rate = 0.18;
                else
                    rate = 0.22;

                return amount * rate * (months / 12.0);
            }
            else if (loanType == "Mortgage")
            {
                double rate;
                if (months <= 60)
                    rate = 0.08;
                else if (months <= 120)
                    rate = 0.10;
                else
                    rate = 0.12;

                double fee = amount * 0.02;
                return (amount * rate * (months / 12.0)) + fee;
            }
            else if (loanType == "Auto")
            {
                double rate;
                if (months <= 24)
                    rate = 0.06;
                else if (months <= 48)
                    rate = 0.08;
                else
                    rate = 0.10;

                double processingFee = 500;
                double totalInterest = amount * rate * (months / 12.0);

                if (amount > 30000)
                    totalInterest *= 0.9;

                return totalInterest + processingFee;
            }
            else if (loanType == "Business")
            {
                double rate = 0.12;
                double totalInterest = amount * rate * (months / 12.0);

                if (amount > 100000)
                    totalInterest *= 0.85;

                if (months > 36)
                    totalInterest *= 1.1;

                return totalInterest + 2000;
            }
            else if (loanType == "Student")
            {
                double rate = 0.05;
                double gracePeriodMonths = 6;
                double totalMonths = months + gracePeriodMonths;
                return amount * rate * (totalMonths / 12.0);
            }
            else
            {
                throw new Exception($"Unknown loan type: {loanType}");
            }
        }

        public string GetLoanRequirements(string loanType, double amount)
        {
            if (loanType == "Personal")
            {
                if (amount > 50000)
                    return "Requires salary certificate and credit check";
                return "Requires valid ID and proof of income";
            }
            else if (loanType == "Mortgage")
            {
                return "Requires property appraisal, credit check, title deed, and 20% down payment";
            }
            else if (loanType == "Auto")
            {
                return "Requires vehicle invoice, insurance policy, and valid driver license";
            }
            else if (loanType == "Business")
            {
                return "Requires business plan, financial statements, tax returns for 2 years";
            }
            else if (loanType == "Student")
            {
                return "Requires enrollment certificate and valid student ID";
            }
            else
            {
                throw new Exception($"Unknown loan type: {loanType}");
            }
        }
    }
}
