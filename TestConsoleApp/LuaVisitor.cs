using NuDoq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;

namespace TestConsoleApp {
    internal class LuaVisitor : Visitor {
        TextWriter output;
        Member lastMember;
        readonly Regex memberFilter = new Regex(@"TestConsoleApp\.Fake\.|UBCommon\.Enums\.|UBCommon\.HandlerEventArgs\.", RegexOptions.Compiled);

        public LuaVisitor(TextWriter output)
            => this.output = output;

        //https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/xmldoc/recommended-tags
        public override void VisitMember(Member member) {
            //Write out previous member as a lua thingy at the bottom of documentation
            if (lastMember is not null)
                output.WriteLine(lastMember.FormatAsLua());

            //Check things you don't want
            bool skip = false;

            //if (!member.Info.MemberType.HasAnyFlag(
            //    MemberTypes.Field |
            //    MemberTypes.Property |
            //    MemberTypes.Constructor |
            //    MemberTypes.Field |
            //    MemberTypes.Event |
            //    MemberTypes.Method |
            //    MemberTypes.NestedType))
            //    skip = true;

            if (member.Info is MethodInfo) {
                var method = member.Info as MethodInfo;
                //...public/abstract/etc?
            }


                //Check if the current member is skipped
                if (!memberFilter.IsMatch(member.Id))
                    skip = true;

            if (skip)
                lastMember = null;
            else 
                lastMember = member;

            //If not give it a header
            if(lastMember is not null)
            output.WriteLine($"--------{member.Id}");
            base.VisitMember(member);
        }

        public override void VisitSummary(Summary summary) {
            if (lastMember is not null)
                output.WriteLine($"---{summary.ToText()}");
            base.VisitSummary(summary);
        }

        public override void VisitParam(Param param) {
            if (lastMember is not null)
                output.WriteLine($"---@param {param.Name} {param.ToText()}");
            base.VisitParam(param);
        }

        public override void VisitEvent(Event @event) {
            if (lastMember is not null)
                output.WriteLine($"---Event {@event.ToText()}");
            base.VisitEvent(@event);
        }

        public override void VisitClass(Class type) {
            if (lastMember is not null)
                output.WriteLine($"---@class {type.ToText()}");
            base.VisitClass(type);
        }

        public override void VisitEnum(NuDoq.Enum type) {
            if (lastMember is not null)
                output.WriteLine($"---Enum {type.ToText()}");
            base.VisitEnum(type);
        }

        public override void VisitField(Field field) {
            if (lastMember is not null)
                output.WriteLine($"---Field {field.ToText()}");
            base.VisitField(field);
        }

        public override void VisitInterface(Interface type) {
            if (lastMember is not null)
                output.WriteLine($"---Interface {type.ToText()}");
            base.VisitInterface(type);
        }

        public override void VisitReturns(Returns returns) {
            if (lastMember is not null)
                output.WriteLine($"---@return {returns.ToText()}");
            base.VisitReturns(returns);
        }

        public override void VisitStruct(Struct type) {
            if (lastMember is not null)
                output.WriteLine($"---Struct {type.ToText()}");
            base.VisitStruct(type);
        }

        public override void VisitProperty(Property property) {
            if (lastMember is not null)
                output.WriteLine($"---Property {property.ToText()}");
            base.VisitProperty(property);
        }

        public override void VisitMethod(Method method) {
            if (lastMember is not null)
                output.WriteLine($"---Method {method.ToText()}");
            base.VisitMethod(method);
        }

        public override void VisitExample(Example example) {
            if (lastMember is not null)
                output.WriteLine("---Example");
            base.VisitExample(example);
        }

        //public override void VisitPara(Para para) {
        //    output.WriteLine();
        //    output.WriteLine();
        //    base.VisitPara(para);
        //    output.WriteLine();
        //    output.WriteLine();
        //}
        //public override void VisitRemarks(Remarks remarks) {
        //    output.WriteLine();
        //    output.WriteLine("## Remarks");
        //    base.VisitRemarks(remarks);
        //}
        //public override void VisitC(C code) {
        //    base.VisitC(code);
        //}
        //public override void VisitCode(Code code) {
        //    // Indent code with 4 spaces according to Markdown syntax.
        //    foreach (var line in code.Content.Split(new[] { Environment.NewLine }, StringSplitOptions.None)) {
        //        output.Write("    ");
        //        output.WriteLine(line);
        //    }
        //    output.WriteLine();
        //    base.VisitCode(code);
        //}
        //public override void VisitText(Text text) {
        //    output.Write(text.Content);
        //    base.VisitText(text);
        //}
        //public override void VisitSee(See see) {
        //    var cref = NormalizeLink(see.Cref);
        //    output.Write(" [{0}]({1}) ", cref.Substring(2), cref);
        //}
        //public override void VisitSeeAlso(SeeAlso seeAlso) {
        //    var cref = NormalizeLink(seeAlso.Cref);
        //    output.WriteLine("[{0}]({1})", cref.Substring(2), cref);
        //}

        string NormalizeLink(string cref)
            => cref.Replace(":", "-").Replace("(", "-").Replace(")", "");
    }
}
