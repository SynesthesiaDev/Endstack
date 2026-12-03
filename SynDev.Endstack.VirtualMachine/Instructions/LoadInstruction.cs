// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using SynDev.Endstack.AST;

namespace SynDev.Endstack.VirtualMachine.Instructions;

public class LoadInstruction : IInstruction
{
    public string Name { get; } = "Load";

    public void Execute(InstructionCall call, FunctionContext context)
    {
        var param = call.GetParamOrThrow();
        if (param.ParamType != TypeDef.VARIABLE)
            throw new InvalidOperationException($"Expected call parameter to be variable name but it was {param.Param.GetType().Name}");

        var item = context.LoadVariable((string)param.Param);

        context.Stack.Push(item);
    }
}
