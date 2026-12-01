// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using SynDev.Endstack.AST;

namespace SynDev.Endstack.VirtualMachine.Instructions;

public sealed class IoInstructions
{
    public class Read : IInstruction
    {
        public string Name { get; } = "IoRead";

        public void Execute(InstructionCall call, FunctionContext context)
        {
            context.Stack.Push((char)Console.Read());
        }
    }

    public class Peek : IInstruction
    {
        public string Name { get; } = "IoPeek";

        public void Execute(InstructionCall call, FunctionContext context)
        {
            context.Stack.Push((char)Console.In.Peek());
        }
    }

    public class Print : IInstruction
    {
        public string Name { get; } = "IoPrint";

        public void Execute(InstructionCall call, FunctionContext context)
        {
            var value = context.Stack.Pop();
            Console.Write(value);
        }
    }

    public class Clear : IInstruction
    {
        public string Name { get; } = "IoClear";

        public void Execute(InstructionCall call, FunctionContext context)
        {
            Console.Clear();
        }
    }

    public class Error : IInstruction
    {
        public string Name { get; } = "Error";

        public void Execute(InstructionCall call, FunctionContext context)
        {
            var arg = call.GetParamTypedOrThrow<string>();
            throw new UserException(arg);
        }
    }
}
