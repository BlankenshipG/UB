using ACE.DatLoader.FileTypes;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Xml;

namespace TestConsoleApp {
    /// <summary>
    /// Utility class to provide documentation for various types where available with the assembly
    /// </summary>
    public static class DocumentationExtensions {
  //      #region MSDN https://docs.microsoft.com/en-us/archive/msdn-magazine/2019/october/csharp-accessing-xml-documentation-via-reflection
  //      internal static Dictionary<string, string> loadedXmlDocumentation =
  //new Dictionary<string, string>();
  //      public static void LoadXmlDocumentation(string xmlDocumentation) {
  //          using (XmlReader xmlReader = XmlReader.Create(new StringReader(xmlDocumentation))) {
  //              while (xmlReader.Read()) {
  //                  if (xmlReader.NodeType == XmlNodeType.Element && xmlReader.Name == "member") {
  //                      string raw_name = xmlReader["name"];
  //                      loadedXmlDocumentation[raw_name] = xmlReader.ReadInnerXml();
  //                  }
  //              }
  //          }
  //      }
  //      // Helper method to format the key strings
  //      private static string XmlDocumentationKeyHelper(
  //       string typeFullNameString,
  //       string memberNameString) {
  //          string key = Regex.Replace(
  //          typeFullNameString, @"\[.*\]",
  //          string.Empty).Replace('+', '.');
  //          if (memberNameString != null) {
  //              key += "." + memberNameString;
  //          }
  //          return key;
  //      }

  //      public static string GetDocumentation(this Type type) {
  //          string key = "T:" + XmlDocumentationKeyHelper(type.FullName, null);
  //          loadedXmlDocumentation.TryGetValue(key, out string documentation);
  //          return documentation;
  //      }
  //      public static string GetDocumentation(this PropertyInfo propertyInfo) {
  //          string key = "P:" + XmlDocumentationKeyHelper(
  //          propertyInfo.DeclaringType.FullName, propertyInfo.Name);
  //          loadedXmlDocumentation.TryGetValue(key, out string documentation);
  //          return documentation;
  //      }
  //      public static string GetDocumentation(this MemberInfo memberInfo) {
  //          var foo = "bar";
  //          if (memberInfo.MemberType.HasFlag(MemberTypes.Field)) {
  //              return ((FieldInfo)memberInfo).GetDocumentation();
  //          }
  //          else if (memberInfo.MemberType.HasFlag(MemberTypes.Property)) {
  //              return ((PropertyInfo)memberInfo).GetDocumentation();
  //          }
  //          else if (memberInfo.MemberType.HasFlag(MemberTypes.Event)) {
  //              return ((EventInfo)memberInfo).GetDocumentation();
  //          }
  //          else if (memberInfo.MemberType.HasFlag(MemberTypes.Constructor)) {
  //              return ((ConstructorInfo)memberInfo).GetDocumentation();
  //          }
  //          else if (memberInfo.MemberType.HasFlag(MemberTypes.Method)) {
  //              return ((MethodInfo)memberInfo).GetDocumentation();
  //          }
  //          //Todo: decide if it matters that this isn't supported.  Didn't see any quick Nuget fix
  //          //else if (memberInfo.MemberType.HasFlag(MemberTypes.TypeInfo) ||
  //          //memberInfo.MemberType.HasFlag(MemberTypes.NestedType)) {
  //          //    return ((TypeInfo)memberInfo).GetDocumentation();
  //          //}
  //          else {
  //              return null;
  //          }
  //      }
  //      public static string GetDocumentation(this ParameterInfo parameterInfo) {
  //          string memberDocumentation = parameterInfo.Member.GetDocumentation();
  //          if (memberDocumentation != null) {
  //              string regexPattern =
  //              Regex.Escape(@"<param name=" + "\"" + parameterInfo.Name + "\"" + @">") +
  //              ".*?" +
  //              Regex.Escape(@"</param>");
  //              Match match = Regex.Match(memberDocumentation, regexPattern);
  //              if (match.Success) {
  //                  return match.Value;
  //              }
  //          }
  //          return null;
  //      }
  //      #endregion

        //https://www.moonsharp.org/mapping.html
        public static string LuaType(this Type type) => type.FullName switch {
            "System.Void" => "",                        //No value
            "System.Null" => "nil",
            "MoonSharp.Interpreter.DynValue" => "*",    //?
            "System.SByte" => "number",
            "System.Byte" => "number",
            "System.Int16" => "number",
            "System.UInt16" => "number",
            "System.Int32" => "number",
            "System.UInt32" => "number",
            "System.Int64" => "number",
            "System.UInt64" => "number",
            "System.Single" => "number",
            "System.Decimal" => "number",
            "System.Double" => "number",
            "System.Boolean" => "boolean",
            "System.String" => "string",
            "System.Text.StringBuilder" => "string",
            "System.Char" => "string",
            "MoonSharp.Interpreter.Table" => "table",
            "MoonSharp.Interpreter.CallbackFunction" => "function",
            "System.Delegate" => "function",
            "System.Object" => "userdata",
            "System.Type" => "userdata",
            "MoonSharp.Interpreter.Closure" => "function",
            "System.Reflection.MethodInfo" => "function",
            "System.Collections.IList" => "table",
            "System.Collections.IDictionary" => "table",
            "System.Collections.IEnumerable" => "iterator",
            "System.Collections.IEnumerator" => "iterator",
            _ when type.Name.EndsWith("EventHandler") => "function", //Todo: figure this out
            _ => throw new NotImplementedException(),
        };

        //#region StackOverflow https://stackoverflow.com/questions/15602606/programmatically-get-summary-comments-at-runtime
        ///// <summary>
        ///// Provides the documentation comments for a specific method
        ///// </summary>
        ///// <param name="methodInfo">The MethodInfo (reflection data ) of the member to find documentation for</param>
        ///// <returns>The XML fragment describing the method</returns>
        //public static XmlElement Documentation(this MethodInfo methodInfo) {
        //    // Calculate the parameter string as this is in the member name in the XML
        //    var parametersString = "";
        //    foreach (var parameterInfo in methodInfo.GetParameters()) {
        //        if (parametersString.Length > 0) {
        //            parametersString += ",";
        //        }

        //        parametersString += parameterInfo.ParameterType.FullName;
        //    }

        //    //AL: 15.04.2008 ==> BUG-FIX remove “()” if parametersString is empty
        //    if (parametersString.Length > 0)
        //        return XmlFromName(methodInfo.DeclaringType, 'M', methodInfo.Name + "(" + parametersString + ")");
        //    else
        //        return XmlFromName(methodInfo.DeclaringType, 'M', methodInfo.Name);
        //}

        ///// <summary>
        ///// Provides the documentation comments for a specific member
        ///// </summary>
        ///// <param name="memberInfo">The MemberInfo (reflection data) or the member to find documentation for</param>
        ///// <returns>The XML fragment describing the member</returns>
        //public static XmlElement Documentation(this MemberInfo memberInfo) {
        //    // First character [0] of member type is prefix character in the name in the XML
        //    return XmlFromName(memberInfo.DeclaringType, memberInfo.MemberType.ToString()[0], memberInfo.Name);
        //}
        ///// <summary>
        ///// Returns the Xml documenation summary comment for this member
        ///// </summary>
        ///// <param name="memberInfo"></param>
        ///// <returns></returns>
        //public static string GetSummary(this MemberInfo memberInfo) {
        //    var element = memberInfo.Documentation();
        //    var summaryElm = element?.SelectSingleNode("summary");
        //    if (summaryElm == null) return "";
        //    return summaryElm.InnerText.Trim();
        //}

        ///// <summary>
        ///// Provides the documentation comments for a specific type
        ///// </summary>
        ///// <param name="type">Type to find the documentation for</param>
        ///// <returns>The XML fragment that describes the type</returns>
        //public static XmlElement Documentation(this Type type) {
        //    // Prefix in type names is T
        //    return XmlFromName(type, 'T', "");
        //}

        ///// <summary>
        ///// Gets the summary portion of a type's documenation or returns an empty string if not available
        ///// </summary>
        ///// <param name="type"></param>
        ///// <returns></returns>
        //public static string GetSummary(this Type type) {
        //    var element = type.Documentation();
        //    var summaryElm = element?.SelectSingleNode("summary");
        //    if (summaryElm == null) return "";
        //    return summaryElm.InnerText.Trim();
        //}

        ///// <summary>
        ///// Obtains the XML Element that describes a reflection element by searching the 
        ///// members for a member that has a name that describes the element.
        ///// </summary>
        ///// <param name="type">The type or parent type, used to fetch the assembly</param>
        ///// <param name="prefix">The prefix as seen in the name attribute in the documentation XML</param>
        ///// <param name="name">Where relevant, the full name qualifier for the element</param>
        ///// <returns>The member that has a name that describes the specified reflection element</returns>
        //private static XmlElement XmlFromName(this Type type, char prefix, string name) {
        //    string fullName;

        //    if (string.IsNullOrEmpty(name))
        //        fullName = prefix + ":" + type.FullName;
        //    else
        //        fullName = prefix + ":" + type.FullName + "." + name;

        //    var xmlDocument = XmlFromAssembly(type.Assembly);

        //    var matchedElement = xmlDocument["doc"]["members"].SelectSingleNode("member[@name='" + fullName + "']") as XmlElement;

        //    return matchedElement;
        //}

        ///// <summary>
        ///// A cache used to remember Xml documentation for assemblies
        ///// </summary>
        //private static readonly Dictionary<Assembly, XmlDocument> Cache = new Dictionary<Assembly, XmlDocument>();

        ///// <summary>
        ///// A cache used to store failure exceptions for assembly lookups
        ///// </summary>
        //private static readonly Dictionary<Assembly, Exception> FailCache = new Dictionary<Assembly, Exception>();

        ///// <summary>
        ///// Obtains the documentation file for the specified assembly
        ///// </summary>
        ///// <param name="assembly">The assembly to find the XML document for</param>
        ///// <returns>The XML document</returns>
        ///// <remarks>This version uses a cache to preserve the assemblies, so that 
        ///// the XML file is not loaded and parsed on every single lookup</remarks>
        //public static XmlDocument XmlFromAssembly(this Assembly assembly) {
        //    if (FailCache.ContainsKey(assembly)) {
        //        throw FailCache[assembly];
        //    }

        //    try {
        //        if (!Cache.ContainsKey(assembly)) {
        //            // load the docuemnt into the cache
        //            Cache[assembly] = XmlFromAssemblyNonCached(assembly);
        //        }

        //        return Cache[assembly];
        //    }
        //    catch (Exception exception) {
        //        FailCache[assembly] = exception;
        //        throw;
        //    }
        //}

        ///// <summary>
        ///// Loads and parses the documentation file for the specified assembly
        ///// </summary>
        ///// <param name="assembly">The assembly to find the XML document for</param>
        ///// <returns>The XML document</returns>
        //private static XmlDocument XmlFromAssemblyNonCached(Assembly assembly) {
        //    var assemblyFilename = assembly.Location;

        //    if (!string.IsNullOrEmpty(assemblyFilename)) {
        //        StreamReader streamReader;

        //        try {
        //            streamReader = new StreamReader(Path.ChangeExtension(assemblyFilename, ".xml"));
        //        }
        //        catch (FileNotFoundException exception) {
        //            throw new Exception("XML documentation not present (make sure it is turned on in project properties when building)", exception);
        //        }

        //        var xmlDocument = new XmlDocument();
        //        xmlDocument.Load(streamReader);
        //        return xmlDocument;
        //    }
        //    else {
        //        throw new Exception("Could not ascertain assembly filename", null);
        //    }
        //}
        //#endregion

    }

    public static class FlagExtensions {
        public static bool HasFlag(this Enum variable, Enum value) {
            if (variable == null)
                return false;

            if (value == null)
                throw new ArgumentNullException("value");

            var a = Convert.ToUInt64(variable);
            var b = Convert.ToUInt64(value);
            return (a & b) != 0;
        }
        //Definitely not optimized
        public static bool HasAllFlags(this Enum value, Enum flags) {
            if (value is null)
                return false;

            if (flags is null)
                throw new ArgumentNullException("value");

            var a = Convert.ToUInt64(value);
            var b = Convert.ToUInt64(flags);

            return (a & b) == b;
        }
        public static bool HasAnyFlag(this Enum value, Enum flags) {
            if (value is null)
                return false;

            if (flags is null)
                throw new ArgumentNullException("value");

            var a = Convert.ToUInt64(value);
            var b = Convert.ToUInt64(flags);

            return (a & b) != 0;
        }
    }
}
