using System;
using System.IO;

namespace PhoneShopManagement.Observer
{
    public class LogObserver : IInventoryObserver
    {
        private string _logFilePath;

        public LogObserver(string logFilePath)
        {
            _logFilePath = logFilePath;
        }

        public void Update(string message, int phoneId, int currentStock)
        {
            try
            {
                string logEntry = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {message} - " +
                                 $"Phone ID: {phoneId}, Stock: {currentStock}\n";

                File.AppendAllText(_logFilePath, logEntry);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Failed to write log: " + ex.Message);
            }
        }
    }
}