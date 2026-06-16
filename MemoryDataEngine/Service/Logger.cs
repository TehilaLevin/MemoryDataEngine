using MemoryDataEngine.Service.DataOperations;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace MemoryDataEngine.Service
{
    public class Logger
    {
        private static Logger? _instance;
        private static readonly object _lock = new object();
        private readonly string _logFilePath = "database_log.txt";
        private Logger() { }

        public static Logger Instance
        {
            get
            {
                lock (_lock)
                {
                    if (_instance == null) _instance = new Logger();
                    return _instance;
                }
            }
        }
        
        public void Subscribe()
        {
            DatabaseOperation.OnOperationLog += Log;
        }
        public void Log(string message)
        {
            string logEntry = $"[{DateTime.Now:HH:mm:ss}] {message}";

            Console.WriteLine(logEntry);

            File.AppendAllText(_logFilePath, logEntry + Environment.NewLine);
        }
    }

    }
