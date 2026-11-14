// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

namespace SynDev.Endstack.AST;

public record InstructionCall(string Name, InstructionParam? Param): IInstructionCall
{
    public override string ToString() => $"InstructionCall(Name={Name}, InstructionParam={Param})";

    public InstructionParam GetParamOrThrow()
    {
        if (Param == null) throw new InvalidOperationException("Expected a call parameter but found none");
        return Param!;
    }

    public T GetParamTypedOrThrow<T>()
    {
        var param = GetParamOrThrow();
        return param.Param is not T typed
            ? throw new InvalidOperationException($"Expected call parameter to be of type {typeof(T).Name} but it was {param.Param.GetType().Name}")
            : typed;
    }
}
