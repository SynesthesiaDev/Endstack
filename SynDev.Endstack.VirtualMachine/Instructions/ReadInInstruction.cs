// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using SynDev.Endstack.AST;

namespace SynDev.Endstack.VirtualMachine.Instructions;

public class ReadInInstruction : IInstruction
{
    public string Name { get; } = "ReadIn";

    public void Execute(InstructionCall call, FunctionContext context)
    {
        var value = context.InBuffer.FirstOrThrow();
        context.Stack.Push(value);
    }
}
