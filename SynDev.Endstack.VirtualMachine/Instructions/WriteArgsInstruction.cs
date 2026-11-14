// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using SynDev.Endstack.AST;

namespace SynDev.Endstack.VirtualMachine.Instructions;

public class WriteArgsInstruction : IInstruction
{
    public string Name { get; } = "WriteArgs";

    public void Execute(InstructionCall call, FunctionContext context)
    {
        var amount = call.GetParamTypedOrThrow<long>();
        var args = context.Stack.PopN(amount);
        context.ArgsBuffer.AddAll(args);
    }
}
