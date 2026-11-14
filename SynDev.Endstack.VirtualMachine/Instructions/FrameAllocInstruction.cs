// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using SynDev.Endstack.AST;

namespace SynDev.Endstack.VirtualMachine.Instructions;

public class FrameAllocInstruction : IInstruction
{
    public string Name { get; } = "FrameAlloc";

    public void Execute(InstructionCall call, FunctionContext context)
    {
        var size = call.GetParamTypedOrThrow<long>();
        context.Frame = new object[size];
    }
}
