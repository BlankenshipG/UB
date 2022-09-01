using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace TestConsoleApp.Fake {   
        public class Foo {
        /// <summary>
        /// Very important string
        /// </summary>
        public string TestString;

        /// <summary>
        /// Less important number
        /// </summary>
        public int TestNum;

        /// <summary>
        /// Unimportant
        /// </summary>
        private string Ignored;

        /// <summary>
        /// Event check
        /// </summary>
        public event OnChangeEventHandler OnChange;

        /// <summary>
        /// Adds two strings
        /// </summary>
        /// <param name="a">The first string</param>
        /// <param name="b">Second string</param>
        /// <returns>Concatenation of two strings</returns>
        public string Concat(string a, string b) => a + b;

        /// <summary>
        /// Enum check
        /// </summary>
        public enum FooEnum { A, B, C }
    }
}
