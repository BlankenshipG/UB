using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace UtilityBelt.Lib {
    public static class InputManager {
        #region consts
        private const int WM_KEYDOWN = 0x0100;
        private const int WM_KEYUP = 0x0101;
        private const int WM_CHAR = 0x0102;

        private const int WM_MOUSEMOVE = 0x0200;
        private const int WM_LBUTTONDOWN = 0x0201;
        private const int WM_LBUTTONUP = 0x0202;

        private const byte VK_HOME = 0x24;
        private const byte VK_DELETE = 0x2E;
        private const byte VK_SHIFT = 0x10;
        private const byte VK_LSHIFT = 0xA0;
        private const byte VK_CAPITAL = 0x14;
        private const byte VK_BACK = 0x08;

        private const uint KEYEVENTF_UNICODE = 0x0004;
        private const int WM_DESTROY = 0x0002;
        private const int WM_ACTIVATEAPP = 0x001C;
        private const int WM_ACTIVATE = 0x0006;
        #endregion consts

        #region imports
        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern bool PostMessage(IntPtr hhwnd, uint msg, IntPtr wparam, UIntPtr lparam);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

        [DllImportAttribute("User32.dll")]
        private static extern IntPtr SetForegroundWindow(IntPtr hWnd);

        [DllImportAttribute("User32.dll")]
        private static extern IntPtr SetBackgroundWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern uint MapVirtualKey(uint uCode, uint uMapType);

        [DllImport("User32.dll")]
        private static extern int SendMessage(IntPtr hWnd, int uMsg, int wParam, string lParam);
        #endregion imports

        private static IntPtr Hwnd { get => UtilityBeltPlugin.Instance.Core.Decal.Hwnd; }

        internal static void KillClient() {
            Util.WriteToDebugLog("Killing Client");
            PostMessage(Hwnd, WM_DESTROY, new IntPtr(0), new UIntPtr(0));
        }
        
        /// <summary>
        /// types out a string, as if the user typed it in on a keyboard
        /// </summary>
        /// <param name="keys"></param>
        public static void TypeKeys(string keys) {
            foreach (char key in keys) {
                PostMessage(Hwnd, WM_CHAR, (IntPtr)key, (UIntPtr)0);
            }
        }

        /// <summary>
        /// left click at the specified client window coordinates
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        public static void LeftClick(int x, int y) {
            int loc = (y * 0x10000) + x;

            PostMessage(Hwnd, WM_MOUSEMOVE, (IntPtr)0x00000000, (UIntPtr)loc);
            PostMessage(Hwnd, WM_LBUTTONDOWN, (IntPtr)0x00000001, (UIntPtr)loc);
            PostMessage(Hwnd, WM_LBUTTONUP, (IntPtr)0x00000000, (UIntPtr)loc);
        }

        /// <summary>
        /// sends a keydown event to the client
        /// </summary>
        /// <param name="key"></param>
        internal static void KeyDown(int key) {
            //Logger.WriteToChat($"KeyDown: {key} {MapVirtualKey((uint)key, 0)}");
            PostMessage(Hwnd, WM_KEYDOWN, (IntPtr)key, (UIntPtr)(0x00000001 | (MapVirtualKey((uint)key, 0) << 16)));
            //PostMessage(Hwnd, WM_CHAR, (IntPtr)key, 0);
        }

        /// <summary>
        /// sends a keyup event to the client
        /// </summary>
        /// <param name="key"></param>
        internal static void KeyUp(int key) {
            //Logger.WriteToChat($"KeyUp: {key} ({MapVirtualKey((uint)key, 0)})");
            PostMessage(Hwnd, WM_KEYUP, (IntPtr)key, (UIntPtr)(0xC0000001 | (MapVirtualKey((uint)key, 0) << 16)));
        }

        /// <summary>
        /// sends a full key down/up event to simulate a keypress
        /// </summary>
        /// <param name="key"></param>
        internal static void KeyPress(int key) {
            KeyDown(key);
            KeyUp(key);
        }

        internal static void ActivateClient() {
            PostMessage(Hwnd, WM_ACTIVATEAPP, (IntPtr)1, UIntPtr.Zero);
            PostMessage(Hwnd, WM_ACTIVATE, (IntPtr)2, UIntPtr.Zero);
        }
    }
}
