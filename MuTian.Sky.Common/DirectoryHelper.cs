using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace MuTian.Sky.Common
{
    public class DirectoryHelper
    {
        public static string GetRuntimeDirectory(string path)
        {
            //ForLinux
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
                return GetLinuxDirectory(path);
            //ForWindows
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                return GetWindowDirectory(path);
            return path;
        }
        public static string GetLinuxDirectory(string path)
        {
            string pathTemp = Path.Combine(path);
            return pathTemp.Replace("\\", "/");
        }
        public static string GetWindowDirectory(string path)
        {
            string pathTemp = Path.Combine(path);
            return pathTemp.Replace("/", "\\");
        }
    }
}
