using System.Text;

namespace TODO_Correction.Services
{
    public class FileLoggerService : ILoggerService
    {
        private readonly string _logDirectory;

        public FileLoggerService()
        {
            _logDirectory = Path.Combine(Directory.GetCurrentDirectory(), "Logs");

            // Create Logs directory if it doesn't exist
            if (!Directory.Exists(_logDirectory))
            {
                Directory.CreateDirectory(_logDirectory);
            }
        }

        public void Log(string message)
        {
            try
            {
                var logFilePath = Path.Combine(_logDirectory, $"log_{DateTime.Now:yyyyMMdd}.txt");

                // Write log entry with timestamp
                using (var writer = new StreamWriter(logFilePath, append: true, Encoding.UTF8))
                {
                    writer.WriteLine(message);
                }
            }
            catch (Exception ex)
            {
                // If logging fails, at least write to console
                Console.WriteLine($"Logging failed: {ex.Message}");
            }
        }
    }
}