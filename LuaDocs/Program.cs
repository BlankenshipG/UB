using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LuaDocs
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var manager = new UBScript.ScriptManager(new UBScript.ScriptManagerOptions());
            var context = new UBScript.ScriptContext(manager);

        }
    }
}
