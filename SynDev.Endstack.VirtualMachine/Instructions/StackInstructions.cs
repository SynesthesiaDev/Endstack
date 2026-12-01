// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using SynDev.Endstack.AST;
using Synesthesia.Utils.Extensions;

namespace SynDev.Endstack.VirtualMachine.Instructions;

public sealed class StackInstructions
{
    public class Push : IInstruction
    {
        public string Name { get; } = "Push";

        public void Execute(InstructionCall call, FunctionContext context)
        {
            context.Stack.Push(call.GetParamOrThrow().Param);
        }
    }

    public class Pop : IInstruction
    {
        public string Name { get; } = "Pop";

        public void Execute(InstructionCall call, FunctionContext context)
        {
            context.Stack.Pop();
        }
    }

    public class Peek : IInstruction
    {
        public string Name { get; } = "Peek";

        public void Execute(InstructionCall call, FunctionContext context)
        {
            context.Stack.Push(context.Stack.Peek());
        }
    }

    public class Clone : IInstruction
    {
        public string Name { get; } = "Clone";

        public void Execute(InstructionCall call, FunctionContext context)
        {
            var item = context.Stack.Pop();
            if (item is object[] arr)
            {
                var cloned = new object[arr.Length];
                arr.CopyTo(cloned);

                context.Stack.Push(arr);
                context.Stack.Push(cloned);
                return;
            }

            context.Stack.Push(item);
            context.Stack.Push(item);
        }
    }

    public class Size : IInstruction
    {
        public string Name { get; } = "Size";

        public void Execute(InstructionCall call, FunctionContext context)
        {
            var size = context.Stack.Count;
            context.Stack.Push(size.ToLong());
        }
    }

    public class Reverse : IInstruction
    {
        public string Name { get; } = "Rev";

        public void Execute(InstructionCall call, FunctionContext context)
        {
            var popped = context.Stack.PopN(context.Stack.Count);
            foreach (object o in popped)
            {
                context.Stack.Push(o);
            }
        }
    }

}
