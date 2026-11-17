using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_GameProject
{
    /// <summary>
    /// Singleton Logger
    /// </summary>
    internal class Logger
    {
        private static Logger instance;
        private static readonly string logPath = "log.txt";

        private Logger() { }

        public static Logger GetInstance()
        {
            if (instance == null)
                instance = new Logger();
            return instance;
        }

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