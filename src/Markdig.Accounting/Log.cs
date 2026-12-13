using System;
using System.Collections.Generic;

namespace Markdig.Accounting
{
    /// <summary>Tiny logger used by the accounting fixture.</summary>
    public static class Log
    {
        private static readonly List<string> Lines = new List<string>();

        public static void Info(string message, params object[] values)
        {
            Lines.Add("[info] " + message + " " + string.Join(" ", values));
        }

        public static void Warn(string message, params object[] values)
        {
            Lines.Add("[warn] " + message + " " + string.Join(" ", values));
        }

        public static int Count
        {
            get { return Lines.Count; }
        }
    }
}
