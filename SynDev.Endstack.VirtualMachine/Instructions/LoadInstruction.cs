// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using SynDev.Endstack.AST;

namespace SynDev.Endstack.VirtualMachine.Instructions;

public class LoadInstruction : IInstruction
{
    public string Name { get; } = "Load";

    public void Execute(InstructionCall call, FunctionContext context)
    {
        var index = call.GetParamTypedOrThrow<long>();

        if (context.Frame == null) throw new InvalidOperationException("Frame is not allocated. Use 'FrameAlloc n' to allocate it (per function)");
        var item = context.Frame[index];

        context.Stack.Push(item);
    }
}
