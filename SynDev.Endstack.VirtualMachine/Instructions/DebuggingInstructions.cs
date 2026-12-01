// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using SynDev.Endstack.AST;
using SynDev.Endstack.Lexer;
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
            var variables = context.Variables.ToListString();

            Log.Debugging(stack, variables, context.Function.Instructions.IndexOf(call), context.Function.Name);
        }
    }
}
