using System;
using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace Ilhado
{
    public static class WindowsProcess
    {
        const uint synchronize = 0x00100000;
        const uint queryLimited = 0x1000;
        const uint snapshotProcesses = 0x2;
        const uint waitDone = 0;
        static readonly IntPtr badHandle = new IntPtr(-1);

        [StructLayout(LayoutKind.Sequential)]
        struct Startup
        {
            public int size;
            public IntPtr reserved;
            public IntPtr desktop;
            public IntPtr title;
            public int x;
            public int y;
            public int width;
            public int height;
            public int columns;
            public int rows;
            public int fill;
            public int flags;
            public short show;
            public short extraSize;
            public IntPtr extra;
            public IntPtr input;
            public IntPtr output;
            public IntPtr error;
        }

        [StructLayout(LayoutKind.Sequential)]
        struct Born
        {
            public IntPtr process;
            public IntPtr thread;
            public uint processId;
            public uint threadId;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        struct Entry
        {
            public uint size;
            public uint usage;
            public uint processId;
            public IntPtr heap;
            public uint module;
            public uint threads;
            public uint parentId;
            public int priority;
            public uint flags;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)] public string file;
        }

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        static extern bool CreateProcessW(string program, StringBuilder command, IntPtr processRights, IntPtr threadRights, bool inherit, uint flags, IntPtr environment, string folder, ref Startup startup, out Born born);

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern IntPtr OpenProcess(uint access, bool inherit, uint processId);

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern uint WaitForSingleObject(IntPtr handle, uint milliseconds);

        [DllImport("kernel32.dll")]
        static extern bool CloseHandle(IntPtr handle);

        [DllImport("kernel32.dll")]
        static extern uint GetCurrentProcessId();

        [DllImport("kernel32.dll")]
        static extern IntPtr GetCurrentProcess();

        [DllImport("kernel32.dll")]
        static extern bool TerminateProcess(IntPtr process, uint code);

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern IntPtr CreateToolhelp32Snapshot(uint flags, uint processId);

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        static extern bool Process32FirstW(IntPtr snapshot, ref Entry entry);

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        static extern bool Process32NextW(IntPtr snapshot, ref Entry entry);

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        static extern bool QueryFullProcessImageNameW(IntPtr process, uint flags, StringBuilder name, ref uint size);

        public static int currentId => (int)GetCurrentProcessId();

        public static int Start(string program, string arguments, string folder)
        {
            var startup = new Startup { size = Marshal.SizeOf<Startup>() };
            var command = new StringBuilder("\"" + program + "\"" + (string.IsNullOrEmpty(arguments) ? string.Empty : " " + arguments));
            if (!CreateProcessW(program, command, IntPtr.Zero, IntPtr.Zero, false, 0, IntPtr.Zero, folder, ref startup, out Born born)) throw new Win32Exception(Marshal.GetLastWin32Error());
            CloseHandle(born.thread);
            CloseHandle(born.process);
            return (int)born.processId;
        }

        public static bool WaitForExit(int processId, int milliseconds)
        {
            IntPtr process = OpenProcess(synchronize, false, (uint)processId);
            if (process == IntPtr.Zero) return true;
            try
            {
                return WaitForSingleObject(process, (uint)milliseconds) == waitDone;
            }
            finally
            {
                CloseHandle(process);
            }
        }

        public static bool IsRunning(string program)
        {
            string wanted = Path.GetFileName(program);
            uint own = GetCurrentProcessId();
            IntPtr snapshot = CreateToolhelp32Snapshot(snapshotProcesses, 0);
            if (snapshot == badHandle) return false;
            try
            {
                var entry = new Entry { size = (uint)Marshal.SizeOf<Entry>() };
                for (bool more = Process32FirstW(snapshot, ref entry); more; more = Process32NextW(snapshot, ref entry))
                {
                    if (entry.processId == own || !string.Equals(entry.file, wanted, StringComparison.OrdinalIgnoreCase)) continue;
                    if (string.Equals(PathOf(entry.processId), program, StringComparison.OrdinalIgnoreCase)) return true;
                }
                return false;
            }
            finally
            {
                CloseHandle(snapshot);
            }
        }

        static string PathOf(uint processId)
        {
            IntPtr process = OpenProcess(queryLimited, false, processId);
            if (process == IntPtr.Zero) return null;
            try
            {
                uint size = 1024;
                var name = new StringBuilder((int)size);
                return QueryFullProcessImageNameW(process, 0, name, ref size) ? name.ToString() : null;
            }
            finally
            {
                CloseHandle(process);
            }
        }

        public static void Quit() => TerminateProcess(GetCurrentProcess(), 0);
    }
}
