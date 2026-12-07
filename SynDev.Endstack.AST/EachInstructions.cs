// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

namespace SynDev.Endstack.AST;

public record EachInstructions(List<IInstructionCall> Instructions, string? Variable) : IInstructionCall
{

}
