using System;
using System.Collections.Generic;
using System.Text;

namespace winsat.helpers
{
    internal class WindowsVersion
    {
        public static int build = Environment.OSVersion.Version.Build;

        // 例：Windows 11 判断
        public static bool isWin11 = build >= 22000;
    }
}
