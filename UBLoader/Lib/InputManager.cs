using Decal.Adapter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace UBLoader.Lib {
    public class InputManager {
        public const int WM_KEYDOWN = 0x0100;
        public const int WM_KEYUP = 0x0101;
        public const int WM_CHAR = 0x0102;

        public const int WM_MOUSEMOVE = 0x0200;
        public const int WM_LBUTTONDOWN = 0x0201;
        public const int WM_LBUTTONUP = 0x0202;

        private const uint KEYEVENTF_UNICODE = 0x0004;
        public const int WM_DESTROY = 0x0002;

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        public static extern bool PostMessage(IntPtr hhwnd, uint msg, IntPtr wparam, UIntPtr lparam);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        public static extern uint MapVirtualKey(uint uCode, uint uMapType);

        public static void SendKey(IntPtr hwnd, IntPtr keyCode, bool extended, bool unicode = false) {
            uint scanCode = MapVirtualKey((uint)keyCode, 0);
            uint lParam;

            if (unicode) keyCode = (IntPtr)WM_CHAR;

            lParam = (0x00000001 | (scanCode << 16));
            if (extended) {
                lParam |= 0x01000000;

            }

            PostMessage(hwnd, unicode ? KEYEVENTF_UNICODE | 0 : (UInt32)WM_KEYDOWN, (IntPtr)keyCode, (UIntPtr)lParam);

            lParam |= 0xC0000000;
            PostMessage(hwnd, unicode ? KEYEVENTF_UNICODE | WM_KEYUP : WM_KEYUP, (IntPtr)keyCode, (UIntPtr)lParam);
        }

        public static void SendKeys(string keys) {
            foreach (char key in keys) {
                PostMessage(CoreManager.Current.Decal.Hwnd, WM_CHAR, (IntPtr)key, (UIntPtr)0);
            }
        }

        public static void LeftClick(int x, int y) {
            int loc = (y * 0x10000) + x;

            PostMessage(CoreManager.Current.Decal.Hwnd, WM_MOUSEMOVE, (IntPtr)0x00000000, (UIntPtr)loc);
            PostMessage(CoreManager.Current.Decal.Hwnd, WM_LBUTTONDOWN, (IntPtr)0x00000001, (UIntPtr)loc);
            PostMessage(CoreManager.Current.Decal.Hwnd, WM_LBUTTONUP, (IntPtr)0x00000000, (UIntPtr)loc);
        }
    }

}
