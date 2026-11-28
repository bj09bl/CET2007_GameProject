using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_GameProject
{
    /// <summary>
    /// Singleton logger that writes timestamped application and battle events to a log file.
    /// </summary>
    internal class Logger
    {
        private static Logger instance;
        private static readonly string logPath = "log.txt";

        private Logger() { }

        /// <summary>
        /// Returns the single shared instance of the logger.
        /// </summary>
        public static Logger GetInstance()
        {
            if (instance == null)
                instance = new Logger();
            return instance;
        }

        /// <summary>
        /// Appends a timestamped message to the log file and handles file write errors safely.
        /// </summary>
        public void Log(string message)
        {
            string entry = "[" + DateTime.Now.ToString("HH:mm:ss") + "] " + message + "\n";
            //Console.WriteLine(entry);

            try
            {
                File.AppendAllText(logPath, entry);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error writing to log file: " + ex.Message);
            }
        }
    }
}