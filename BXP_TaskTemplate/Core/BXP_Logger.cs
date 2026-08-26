using System;
using System.IO;
using System.Reflection;

namespace BXP_TaskTemplate
{
    internal static class BXP_Logger
    {
        private static readonly object oLock = new object();

        private static string LogDir
        {
            get
            {
                string sBaseDir = AppDomain.CurrentDomain.BaseDirectory;
                string sDir = Path.Combine(sBaseDir, "logs");

                if (!Directory.Exists(sDir))
                    Directory.CreateDirectory(sDir);

                return sDir;
            }
        }

        private static string LogFile
        {
            get
            {
                string sAppName = Assembly.GetExecutingAssembly().GetName().Name;
                string sDate = DateTime.Now.ToString("yyyy-MM-dd");
                return Path.Combine(LogDir, $"{sAppName}_{sDate}.log");
            }
        }

        public static void Info(string sMensaje)
        {
            Write("INFO", sMensaje);
        }

        public static void Warn(string sMensaje)
        {
            Write("WARN", sMensaje);
        }

        public static void Error(string sMensaje, Exception ex = null)
        {
            string sTexto = ex == null ? sMensaje : $"{sMensaje} :: {ex}";
            Write("ERROR", sTexto);
        }

        private static void Write(string sNivel, string sMensaje)
        {
            string sLinea = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} {sNivel} {sMensaje}";

            lock (oLock)
            {
                File.AppendAllText(LogFile, sLinea + Environment.NewLine);
            }

            Console.WriteLine(sLinea);
        }
    }
}
