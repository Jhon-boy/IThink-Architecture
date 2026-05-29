namespace IThink_Architecture.SolidPrinciples.After._1_SRP
{
    public interface ILoggerApp
    {
        /// <summary>Logs an error with the associated exception details.</summary>
        /// <param name="message">Error description.</param>
        /// <param name="exception">The exception that occurred.</param>
        void LogError(string message, Exception exception);

        /// <summary>Logs a warning message.</summary>
        /// <param name="message">Warning description.</param>
        void LogWarning(string message);

        /// <summary>Logs an informational message.</summary>
        /// <param name="message">Information description.</param>
        void LogInformation(string message);
    }
}
