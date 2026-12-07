// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using SynDev.Endstack.AST;

namespace SynDev.Endstack.VirtualMachine.Instructions;

public sealed class Arithmetic
{
    public class Add : IInstruction
    {
        public string Name { get; } = "Add";

        public void Execute(InstructionCall call, FunctionContext ctx)
        {
            var right = ctx.Stack.Pop();
            var left = ctx.Stack.Pop();

            if (IsFloat(left) || IsFloat(right))
                ctx.Stack.Push(ToDouble(left) + ToDouble(right));
            else
                ctx.Stack.Push(ToLong(left) + ToLong(right));
        }
    }

    public class Subtract : IInstruction
    {
        public string Name { get; } = "Sub";

        public void Execute(InstructionCall call, FunctionContext ctx)
        {
            var right = ctx.Stack.Pop();
            var left = ctx.Stack.Pop();

            if (IsFloat(left) || IsFloat(right))
                ctx.Stack.Push(ToDouble(left) - ToDouble(right));
            else
                ctx.Stack.Push(ToLong(left) - ToLong(right));
        }
    }

    public class Multiply : IInstruction
    {
        public string Name { get; } = "Mult";

        public void Execute(InstructionCall call, FunctionContext ctx)
        {
            var right = ctx.Stack.Pop();
            var left = ctx.Stack.Pop();

            if (IsFloat(left) || IsFloat(right))
                ctx.Stack.Push(ToDouble(left) * ToDouble(right));
            else
                ctx.Stack.Push(ToLong(left) * ToLong(right));
        }
    }

    public class Divide : IInstruction
    {
        public string Name { get; } = "Div";

        public void Execute(InstructionCall call, FunctionContext ctx)
        {
            var right = ctx.Stack.Pop();
            var left = ctx.Stack.Pop();

            if (IsFloat(left) || IsFloat(right))
                ctx.Stack.Push(ToDouble(left) / ToDouble(right));
            else
                ctx.Stack.Push(ToLong(left) / ToLong(right));
        }
    }

    public class Modulo : IInstruction
    {
        public string Name { get; } = "Mod";

        public void Execute(InstructionCall call, FunctionContext ctx)
        {
            var right = ctx.Stack.Pop();
            var left = ctx.Stack.Pop();

            if (IsFloat(left) || IsFloat(right))
                ctx.Stack.Push(ToDouble(left) % ToDouble(right));
            else
                ctx.Stack.Push(ToLong(left) % ToLong(right));
        }
    }

    public class MoreThan : IInstruction
    {
        public string Name { get; } = "MoreThan";

        public void Execute(InstructionCall call, FunctionContext ctx)
        {
            var right = ctx.Stack.Pop();
            var left = ctx.Stack.Pop();

            if (IsFloat(left) || IsFloat(right))
                ctx.Stack.Push(ToDouble(left) > ToDouble(right));
            else
                ctx.Stack.Push(ToLong(left) > ToLong(right));
        }
    }

    public class MoreThanEquals : IInstruction
    {
        public string Name { get; } = "MoreThanEquals";

        public void Execute(InstructionCall call, FunctionContext ctx)
        {
            var right = ctx.Stack.Pop();
            var left = ctx.Stack.Pop();

            if (IsFloat(left) || IsFloat(right))
                ctx.Stack.Push(ToDouble(left) >= ToDouble(right));
            else
                ctx.Stack.Push(ToLong(left) >= ToLong(right));
        }
    }


    public class LessThan : IInstruction
    {
        public string Name { get; } = "LessThan";

        public void Execute(InstructionCall call, FunctionContext ctx)
        {
            var right = ctx.Stack.Pop();
            var left = ctx.Stack.Pop();

            if (IsFloat(left) || IsFloat(right))
                ctx.Stack.Push(ToDouble(left) < ToDouble(right));
            else
                ctx.Stack.Push(ToLong(left) < ToLong(right));
        }
    }

    public class LessThanEquals : IInstruction
    {
        public string Name { get; } = "LessThanEquals";

        public void Execute(InstructionCall call, FunctionContext ctx)
        {
            var right = ctx.Stack.Pop();
            var left = ctx.Stack.Pop();

            if (IsFloat(left) || IsFloat(right))
                ctx.Stack.Push(ToDouble(left) <= ToDouble(right));
            else
                ctx.Stack.Push(ToLong(left) <= ToLong(right));
        }
    }

    public class Increment : IInstruction
    {
        public string Name { get; } = "Inc";

        public void Execute(InstructionCall call, FunctionContext context)
        {
            var item = context.Stack.Pop();
            if (IsFloat(item))
                context.Stack.Push(ToDouble(item) + 1.0);
            else
                context.Stack.Push(ToLong(item) + 1);
        }
    }

    public class Decrement : IInstruction
    {
        public string Name { get; } = "Dec";

        public void Execute(InstructionCall call, FunctionContext context)
        {
            var item = context.Stack.Pop();
            if (IsFloat(item))
                context.Stack.Push(ToDouble(item) - 1.0);
            else
                context.Stack.Push(ToLong(item) - 1);
        }
    }


    public static bool IsFloat(object o) => o is float or double;

    public static long ToLong(object o) =>
        o switch
        {
            sbyte s => s,
            byte b => b,
            short s => s,
            ushort u => u,
            int i => i,
            uint u => u,
            long l => l,
            _ => throw new Exception($"not an integer: {o.GetType()}")
        };

    public static double ToDouble(object o) =>
        o switch
        {
            sbyte s => s, byte b => b, short s => s, ushort u => u,
            int i => i, uint u => u, long l => l, ulong ul => ul,
            float f => f, double d => d, decimal m => (double)m,
            _ => throw new Exception($"not a number: {o.GetType()}")
        };
}
