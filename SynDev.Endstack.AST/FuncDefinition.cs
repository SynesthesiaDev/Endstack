// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using Synesthesia.Utils.Extensions;

namespace SynDev.Endstack.AST;

public record FuncDefinition(string Name, ParamDef ReturnType, ParamDef[] Arguments, IInstructionCall[] Instructions) : INode
{
    public override string ToString() => $"FuncDefinition(Name={Name}, ReturnType={ReturnType}, Arguments={Arguments.ToListString()}, Instructions={Instructions.ToListString()})";
}
