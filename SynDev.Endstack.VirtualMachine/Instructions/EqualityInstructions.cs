// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Globalization;
using SynDev.Endstack.AST;

namespace SynDev.Endstack.VirtualMachine.Instructions;

public sealed class EqualityInstructions
{

    public class NotEqualsInstruction : IInstruction
    {
        public string Name { get; } = "Neq";

        public void Execute(InstructionCall call, FunctionContext context)
        {
            var b = context.Stack.Pop();
            var a = context.Stack.Pop();

            var neq = !ValueEquals(a, b);
            context.Stack.Push(neq);
        }
    }

    public class EqualsInstruction : IInstruction
    {
        public string Name { get; } = "Eq";

        public void Execute(InstructionCall call, FunctionContext context)
        {
            var b = context.Stack.Pop();
            var a = context.Stack.Pop();

            var eq = ValueEquals(a, b);
            context.Stack.Push(eq);
        }
    }

    public class OrInstruction : IInstruction
    {
        public string Name { get; } = "Or";

        public void Execute(InstructionCall call, FunctionContext context)
        {
            var b = context.Stack.PopTypedOrThrow<bool>();
            var a = context.Stack.PopTypedOrThrow<bool>();

            var or = a || b;
            context.Stack.Push(or);
        }
    }

    public class AndInstruction : IInstruction
    {
        public string Name { get; } = "And";

        public void Execute(InstructionCall call, FunctionContext context)
        {
            var b = context.Stack.PopTypedOrThrow<bool>();
            var a = context.Stack.PopTypedOrThrow<bool>();

            context.Stack.Push(a && b);
        }
    }

    public class NotInstruction : IInstruction
    {
        public string Name { get; } = "Not";

        public void Execute(InstructionCall call, FunctionContext context)
        {
            context.Stack.Push(!context.Stack.PopTypedOrThrow<bool>());
        }
    }


    public static bool ValueEquals(object? a, object? b)
    {
        if (a is null || b is null) return ReferenceEquals(a, b);
        if (IsNumeric(a) && IsNumeric(b))
            return Convert.ToDecimal(a, CultureInfo.InvariantCulture) == Convert.ToDecimal(b, CultureInfo.InvariantCulture);
        return a.Equals(b);
    }

    public static bool IsNumeric(object o) =>
        o is sbyte or byte or short or ushort or int or uint or long or ulong
            or float or double or decimal;
}
