// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using SynDev.Endstack.AST;

namespace SynDev.Endstack.VirtualMachine.Instructions;

public class ReadArgsInstruction : IInstruction
{
    public string Name { get; } = "ReadArgs";

    public void Execute(InstructionCall call, FunctionContext context)
    {
        var amount = call.GetParamTypedOrThrow<int>();
        var args = context.ArgsBuffer.ReadN(amount);
        foreach (object arg in args)
        {
            context.Stack.Push(arg);
        }
    }
}
