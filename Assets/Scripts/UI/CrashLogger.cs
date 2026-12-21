using System;
using System.IO;
using UnityEngine;

namespace TechLine.UI
{
    public static class CrashLogger
    {
        private static string LogPath
        {
            get { return Path.Combine(Application.persistentDataPath, "techline-crash.log"); }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Initialize()
        {
            AppDomain.CurrentDomain.UnhandledException += OnUnhandledException;
        }

        private static void OnUnhandledException(object sender, UnhandledExceptionEventArgs args)
        {
            Write(args.ExceptionObject != null ? args.ExceptionObject.ToString() : "Unknown unhandled exception");
        }

        public static void Write(string message)
        {
            try
            {
                File.AppendAllText(LogPath, DateTime.Now.ToString("O") + " " + message + Environment.NewLine);
            }
            catch (Exception)
            {
                // Logging must never interrupt gameplay.
            }
        }
    }
}
