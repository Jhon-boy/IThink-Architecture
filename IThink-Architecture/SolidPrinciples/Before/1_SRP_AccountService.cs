using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Mail;

namespace IThink_Architecture.SolidPrinciples.Before
{
    public class AccountService
    {
        private readonly string _connectionString;

        public AccountService(string connectionString)
        {
            _connectionString = connectionString;
        }

        public void OpenAccount(string customerName, string email, string accountType, double initialDeposit)
        {
            if (string.IsNullOrWhiteSpace(customerName))
                throw new Exception("Customer name is required");

            if (string.IsNullOrWhiteSpace(email))
                throw new Exception("Email is required");

            if (initialDeposit < 0)
                throw new Exception("Initial deposit cannot be negative");

            if (accountType == "Checking" && initialDeposit < 100)
                throw new Exception("Checking account requires minimum $100 deposit");

            if (accountType == "Savings" && initialDeposit < 50)
                throw new Exception("Savings account requires minimum $50 deposit");

            var accountNumber = DateTime.Now.Ticks.ToString().Substring(0, 10);
            var createdAt = DateTime.Now;

            var sql = $"INSERT INTO Accounts (AccountNumber, CustomerName, Email, AccountType, Balance, CreatedAt) " +
                      $"VALUES ('{accountNumber}', '{customerName}', '{email}', '{accountType}', {initialDeposit}, '{createdAt:yyyy-MM-dd HH:mm:ss}')";

            File.WriteAllText("log.txt", $"[{DateTime.Now}] Opening account for {customerName}...");

            var lines = new List<string>();
            if (File.Exists("database.txt"))
            {
                lines.AddRange(File.ReadAllLines("database.txt"));
            }
            lines.Add($"{accountNumber}|{customerName}|{email}|{accountType}|{initialDeposit}|{createdAt}");
            File.WriteAllLines("database.txt", lines);

            File.AppendAllText("log.txt", Environment.NewLine + $"[{DateTime.Now}] Account {accountNumber} created successfully.");

            using var smtp = new SmtpClient("smtp.bank.com");
            smtp.Send("noreply@bank.com", email, "Account Created", $"Your account {accountNumber} has been created.");

            File.AppendAllText("log.txt", Environment.NewLine + $"[{DateTime.Now}] Email sent to {email}");
        }

        public void GenerateMonthlyReport()
        {
            if (!File.Exists("database.txt"))
            {
                Console.WriteLine("No accounts found.");
                return;
            }

            var lines = File.ReadAllLines("database.txt");
            var reportFile = $"report_{DateTime.Now:yyyyMM}.txt";
            var totalBalance = 0.0;
            var count = 0;

            using var writer = new StreamWriter(reportFile);

            writer.WriteLine("=== Monthly Account Report ===");
            writer.WriteLine($"Generated: {DateTime.Now:yyyy-MM-dd HH:mm}");
            writer.WriteLine();

            foreach (var line in lines)
            {
                var parts = line.Split('|');
                if (parts.Length >= 6)
                {
                    var accountNumber = parts[0];
                    var customerName = parts[1];
                    var accountType = parts[3];
                    var balance = double.Parse(parts[4]);

                    writer.WriteLine($"Account: {accountNumber} | Customer: {customerName} | Type: {accountType} | Balance: {balance:C}");
                    totalBalance += balance;
                    count++;
                }
            }

            writer.WriteLine();
            writer.WriteLine($"Total Accounts: {count}");
            writer.WriteLine($"Total Balance: {totalBalance:C}");

            Console.WriteLine($"Report generated: {reportFile}");
        }

        public void Transfer(string fromAccount, string toAccount, double amount)
        {
            if (amount <= 0)
                throw new Exception("Amount must be positive");

            if (!File.Exists("database.txt"))
                throw new Exception("No accounts found");

            var lines = new List<string>(File.ReadAllLines("database.txt"));
            var fromUpdated = false;
            var toUpdated = false;

            for (int i = 0; i < lines.Count; i++)
            {
                var parts = lines[i].Split('|');
                if (parts.Length >= 6)
                {
                    if (parts[0] == fromAccount)
                    {
                        var balance = double.Parse(parts[4]);
                        if (balance < amount)
                            throw new Exception("Insufficient funds");

                        balance -= amount;
                        parts[4] = balance.ToString();
                        lines[i] = string.Join("|", parts);
                        fromUpdated = true;
                    }

                    if (parts[0] == toAccount)
                    {
                        var balance = double.Parse(parts[4]);
                        balance += amount;
                        parts[4] = balance.ToString();
                        lines[i] = string.Join("|", parts);
                        toUpdated = true;
                    }
                }
            }

            if (!fromUpdated)
                throw new Exception("Source account not found");
            if (!toUpdated)
                throw new Exception("Destination account not found");

            File.WriteAllLines("database.txt", lines);
            File.AppendAllText("log.txt", Environment.NewLine + $"[{DateTime.Now}] Transferred {amount:C} from {fromAccount} to {toAccount}");
        }
    }
}
