using System;
using System.Net.Http;
using System.Net.Mail;
using System.Text.Json;

namespace IThink_Architecture.SolidPrinciples.Before
{
    public class TransferProcessor
    {
        public void ProcessTransfer(string fromAccount, string toAccount, double amount, string transferType)
        {
            Console.WriteLine($"Processing {transferType} transfer of {amount:C} from {fromAccount} to {toAccount}");

            var logger = new FileLogger();
            logger.Log($"Transfer started: {fromAccount} -> {toAccount} for {amount:C}");

            var database = new Database();
            var fromBalance = database.GetBalance(fromAccount);
            var toBalance = database.GetBalance(toAccount);

            if (fromBalance < amount)
            {
                logger.Log($"Transfer failed: insufficient funds in {fromAccount}");
                throw new Exception("Insufficient funds");
            }

            database.UpdateBalance(fromAccount, fromBalance - amount);
            database.UpdateBalance(toAccount, toBalance + amount);

            logger.Log($"Transfer completed: {amount:C} transferred successfully");

            var emailService = new EmailService();
            emailService.SendEmail(fromAccount, "Transfer Sent", $"You sent {amount:C} to account {toAccount}");
            emailService.SendEmail(toAccount, "Transfer Received", $"You received {amount:C} from account {fromAccount}");

            if (amount > 10000)
            {
                var fraudService = new FraudDetectionService();
                fraudService.ReviewTransaction(fromAccount, toAccount, amount);
            }

            if (transferType == "International")
            {
                var exchangeRateService = new ExchangeRateService();
                var rate = exchangeRateService.GetRate("USD", "EUR");
                var convertedAmount = amount * rate;
                logger.Log($"International transfer: {amount:C} USD = {convertedAmount:C} EUR");
            }
        }
    }

    public class FileLogger
    {
        public void Log(string message)
        {
            System.IO.File.AppendAllText("transfer_log.txt", $"[{DateTime.Now}] {message}{Environment.NewLine}");
        }
    }

    public class Database
    {
        public double GetBalance(string accountNumber)
        {
            var lines = System.IO.File.ReadAllLines("database.txt");
            foreach (var line in lines)
            {
                var parts = line.Split('|');
                if (parts.Length >= 6 && parts[0] == accountNumber)
                {
                    return double.Parse(parts[4]);
                }
            }
            return 0;
        }

        public void UpdateBalance(string accountNumber, double newBalance)
        {
            var lines = new System.Collections.Generic.List<string>(System.IO.File.ReadAllLines("database.txt"));
            for (int i = 0; i < lines.Count; i++)
            {
                var parts = lines[i].Split('|');
                if (parts.Length >= 6 && parts[0] == accountNumber)
                {
                    parts[4] = newBalance.ToString();
                    lines[i] = string.Join("|", parts);
                    break;
                }
            }
            System.IO.File.WriteAllLines("database.txt", lines);
        }
    }

    public class EmailService
    {
        public void SendEmail(string accountNumber, string subject, string body)
        {
            var client = new SmtpClient("smtp.bank.com");
            client.Send("noreply@bank.com", $"{accountNumber}@bank.com", subject, body);
        }
    }

    public class FraudDetectionService
    {
        public void ReviewTransaction(string from, string to, double amount)
        {
            var httpClient = new HttpClient();
            var payload = new { From = from, To = to, Amount = amount, Date = DateTime.Now };
            var json = JsonSerializer.Serialize(payload);
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
            httpClient.PostAsync("https://fraud-api.bank.com/review", content).Wait();
        }
    }

    public class ExchangeRateService
    {
        public double GetRate(string fromCurrency, string toCurrency)
        {
            var httpClient = new HttpClient();
            var response = httpClient.GetAsync($"https://api.exchangerate.com/latest?from={fromCurrency}&to={toCurrency}").Result;
            var json = response.Content.ReadAsStringAsync().Result;
            var data = JsonSerializer.Deserialize<ExchangeRateResponse>(json);
            return data?.Rate ?? 1.0;
        }
    }

    public class ExchangeRateResponse
    {
        public double Rate { get; set; }
    }
}
