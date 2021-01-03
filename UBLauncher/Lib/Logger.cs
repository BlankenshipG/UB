using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace UBLauncher.Lib {
    static class Logger {
        public static void TryWrite(string fileName, string data, bool append = true) {
            try {
                using (FileStream fs = new FileStream(fileName,
                                          append ? FileMode.Append : FileMode.OpenOrCreate,
                                          FileAccess.Write,
                                          FileShare.ReadWrite)) {
                    using (StreamWriter sr = new StreamWriter(fs)) {
                        if (!append) {
                            sr.BaseStream.SetLength(0);
                        }
                        sr.Write(data + "\n");
                    }
                }
            }
            catch (IOException) {
            }
        }

        public static void Log(string message) {
            var fileName = Path.Combine(Path.GetDirectoryName(Assembly.GetAssembly(typeof(Logger)).Location), "log.txt");
            TryWrite(fileName, message, true);
        }
    }
}
