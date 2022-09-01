using NuDoq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;

namespace TestConsoleApp {
    public static class LuaFormat {

        public static string FormatAsLua(this Member member) {
            if (member.Info is null)
                return "---null - " + member.Kind;
            //Global object
            var info = member.Info;
            var sb = new StringBuilder();

            sb.AppendLine($"{info.Name} ={{}};");
            return sb.ToString();

            //member.Kind
            //Functions
            //foreach (var m in e.GetMethods()) {
            //    if (!m.IsPublic)
            //        continue;
            //    if (m.DeclaringType != e)
            //        continue;
            //    if (m.IsAbstract)
            //        continue;
            //    //Alt -- m.Attributes.HasAnyFlag(MethodAttributes.Private | MethodAttributes.Abstract | MethodAttributes.Assembly) //...

            //    sb.AppendLine($"--- {m.Documentation()}");
            //    foreach (ParameterInfo p in m.GetParameters()) {
            //        sb.AppendLine($"--- @param {p.Name} {p.ParameterType.LuaType()}");// {p.GetDocumentation()}");
            //    }
            //    sb.AppendLine($"--- @return {m.ReturnType.LuaType()} {m.ReturnParameter.Name} {m.ReturnType.Documentation()}");

            //    sb.Append($"{type}.{m.Name}=function(");

            //    //Parameters
            //    int numParams = m.GetParameters().Length - 1;
            //    foreach (ParameterInfo p in m.GetParameters()) {
            //        sb.Append($"{p.Name}__{p.ParameterType.Name}{(numParams-- == 0 ? "" : ",")}");
            //    }
            //    sb.AppendLine(") end");
            //}

            return "";
        }
    }
}
