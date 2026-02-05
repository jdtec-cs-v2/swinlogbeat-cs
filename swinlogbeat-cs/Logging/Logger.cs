using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;

namespace swinlogbeat_cs.Logging
{
    public class Logger
    {
        private static Logger logger =null;

        private string logFilePath;
        private readonly Queue<string> logQueue = new Queue<string>();
        private readonly object queueLock = new object(); 
        private Thread logThread;
        private bool isLogging = true;

        public string LogFilePath { get => logFilePath; set => logFilePath = value; }

        public static void InitLogger(string logFilePath)
        {
            Logger logger = new Logger();
            logger.LogFilePath = logFilePath;
            logger.init();
            Logger.logger=logger;
        }

        public static Logger GetLogger()
        {
            return Logger.logger;

        }
        private void init()
        {
            this.logThread = new Thread(ProcessLogQueue)
            {
                IsBackground = true
            };
            logThread.Start();

        }

        public void info(string message)
        {
            write(message, "Info:");
        }

        public void err(string message)
        {
            write(message, "Error:");
        }

        private void write(string message,string msgType)
        {
            string prefix = $"[{msgType} {DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")},tid({Thread.CurrentThread.ManagedThreadId})]:";

            lock (queueLock)
            {
                logQueue.Enqueue($"{prefix}{message}");
            }
        }

        public void StopLogging()
        {
            isLogging = false;
            logThread.Join(); 
        }

        private void ProcessLogQueue()
        {
            while (isLogging || logQueue.Count > 0)
            {
                string logMessage = null;

                lock (queueLock)
                {
                    if (logQueue.Count > 0)
                    {
                        logMessage = logQueue.Dequeue();
                    }
                }

                if (logMessage != null)
                {
                    WriteLogToFile(logMessage);
                }
                else
                {
                    Thread.Sleep(3000);
                }
            }
        }

        private void WriteLogToFile(string message)
        {
            try
            {
                using (StreamWriter writer = new StreamWriter(LogFilePath +"log_"+ DateTime.Now.ToString("yyyyMMdd")+".log", true))
                {
                    writer.WriteLine($"{message}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to write to log file: {ex.Message}");
            }
        }

        
    }
}
