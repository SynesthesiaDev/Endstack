// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using SynDev.Endstack.AST;
using SynDev.Endstack.Lexer;
using Synesthesia.Utils.Extensions;

namespace SynDev.Endstack.VirtualMachine.Instructions;

public class CallInstruction : IInstruction
{
    public string Name { get; } = "Call";

    public void Execute(InstructionCall call, FunctionContext context)
    {
        var functionName = call.GetParamOrThrow().Param as string;
        var func = context.Runtime.NamedProgram.GetOrNull(functionName!);

        if (func == null)
        {
            if (functionName!.StartsWith("Std::"))
                throw new RuntimeException($"Function with name {functionName} was not found!", "Did you 'import \"std.ends\"'?");
            else
                throw new RuntimeException($"Function with name {functionName} was not found!");
        }

        if (context.Stack.Count < func.Arguments.Length)
        {
            var p = context.Stack.Count == 1 ? "item" : "items";
            throw new RuntimeException($"Function {func.Name} expected {func.Arguments.Length} arguments but stack has only {context.Stack.Count} {p}");
        }

        //TODO multiple return types
        var ranContext = context.Runtime.RunFunction(func, context);
        if (ranContext.Function.ReturnType != TypeDef.VOID)
        {
            context.Stack.Push(ranContext.Stack.PopTypeChecked(ranContext.Function.ReturnType.Type));
        }
    }
}
