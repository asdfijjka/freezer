using Microsoft.Win32;
using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace Freezer
{
    internal class Program
    {
        [DllImport("ntdll.dll")]
        public static extern void NtSuspendProcess(IntPtr processHandle);
        public static void FreezeProcess(Process p)
        {
            IntPtr handle;
            handle = p.Handle; // Sets the handle to the processes handle
            NtSuspendProcess(handle);
            p.Dispose();
        }

        static void payload()
        {
            Random rand = new Random();

            for (int i = 0; i < rand.Next(50, 128); i++)
            {
                new Thread(() => MessageBox.Show("Your PC is gonna be unresponsive you DUMBASS!", $"Dear {Environment.UserName}", MessageBoxButtons.OK, MessageBoxIcon.Error)).Start();
            }

            while (true)
            {
                foreach (Process p in Process.GetProcesses())
                {
                    if (p.ProcessName != "Freezer")
                    {
                        try { FreezeProcess(p); } catch { }
                    }
                }
            }
        }

        static void Main(string[] args)
        {
            RegistryKey k = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\Freezer\");

            // Reg checking
            using (k)
            {
                // Checks if it meets some conditions and if it meets these conditions, a warning gets displayed
                // THIS ONLY ACCEPTS DWORD
                if (k == null || k.GetValue("disablewarn") == null || (int)k.GetValue("disablewarn") != 1)
                {
                    // Warning text is a variable to reduce clutter.
                    string w = $"Hello, {Environment.UserName}. You are about to run a (joke) program titled \"Freezer\". \n\n" +
                        $"This program finds every process running on this computer and attempts to freeze it. \n\n" +
                        $"Despite it not being destructive in nature, it could potentially cause data loss if you are not careful enough.\n\nPress OK to continue on.";

                    if (MessageBox.Show(w, $"A warning to {Environment.UserName}", MessageBoxButtons.OKCancel, MessageBoxIcon.Information) == DialogResult.OK)
                    {
                        payload();
                    }
                }
                else
                {
                    payload();
                }
            }
        }
    }
}
