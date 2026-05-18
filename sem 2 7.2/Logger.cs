using System;
using System.IO;

namespace Lab7_2
{
    public static class Logger
    {
        private static readonly object _sync = new object();

        public static void Write(string msg)
        {
            string entry = $"{DateTime.Now:HH:mm:ss} | {msg}";
            lock (_sync) 
            {
                Console.WriteLine(entry);
                File.AppendAllText("protocol.log", entry + "\n");
            }
        }
    }
}