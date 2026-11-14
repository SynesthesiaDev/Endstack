// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using SynDev.Endstack.AST;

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

    public class Clone : IInstruction
    {
        public string Name { get; } = "Clone";

        public void Execute(InstructionCall call, FunctionContext context)
        {
            var item = context.Stack.Pop();
            context.Stack.Push(item);
            context.Stack.Push(item);
        }
    }
}
