// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using SynDev.Endstack.AST;

namespace SynDev.Endstack.VirtualMachine.Instructions;

public class StoreInstruction : IInstruction
{
    public string Name { get; } = "Store";

    public void Execute(InstructionCall call, FunctionContext context)
    {
        var item = context.Stack.Pop();
        var index = call.GetParamTypedOrThrow<long>();

        if (context.Frame == null) throw new InvalidOperationException("Frame is not allocated. Use 'FrameAlloc n' to allocate it (per function)");
        context.Frame[index] = item;
    }
}
