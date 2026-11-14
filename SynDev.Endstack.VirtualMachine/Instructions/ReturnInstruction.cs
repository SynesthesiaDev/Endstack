// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using SynDev.Endstack.AST;

namespace SynDev.Endstack.VirtualMachine.Instructions;

public class ReturnInstruction : IInstruction
{
    public string Name { get; } = "Return";

    public void Execute(InstructionCall call, FunctionContext context)
    {
        context.Halted = true;

        if (context.Function.Name == "Main")
        {
            Environment.ExitCode = (int)context.OutBuffer.FirstTypedOrThrow<long>();
        }
    }
}
