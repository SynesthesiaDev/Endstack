// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using SynDev.Endstack.AST;
using Synesthesia.Utils.Extensions;

namespace SynDev.Endstack.VirtualMachine.Instructions;

public sealed class DebuggingInstructions
{
    public class Debug : IInstruction
    {
        public string Name { get; } = "Debug";

        public void Execute(InstructionCall call, FunctionContext context)
        {
            var stack = context.Stack.ToArray().ToListString();
            var inBuffer = context.InBuffer.All().ToListString();
            var outBuffer = context.InBuffer.All().ToListString();
            var argsBuffer = context.InBuffer.All().ToListString();
            var frame = context.Frame?.ToListString() ?? "null";
            Console.WriteLine(" ");
            Console.WriteLine($"stack: {stack}");
            Console.WriteLine($"in: {inBuffer}");
            Console.WriteLine($"out: {outBuffer}");
            Console.WriteLine($"args: {argsBuffer}");
            Console.WriteLine($"frame: {frame}");
            Console.WriteLine(" ");
        }
    }
}
