// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using SynDev.Endstack.AST;
using Synesthesia.Utils.Extensions;

namespace SynDev.Endstack.VirtualMachine;

public class FunctionContext
{
    public readonly Stack<object> Stack = new Stack<object>();
    public readonly Dictionary<string, object> Variables = new Dictionary<string, object>();

    public IInstructionCall? Current;

    public required Runtime Runtime { get; init; }
    public required FuncDefinition Function { get; init; }
    public bool Halted { get; set; }

    public object LoadVariable(string name)
    {
        return name.StartsWith('$') ? Runtime.GlobalVariables.GetValueOrThrow(name) : Variables.GetValueOrThrow(name);
    }

    public void StoreVariable(string name, object value)
    {
        if (name.StartsWith('$'))
        {
            Runtime.GlobalVariables[name] = value;
        }
        else
        {
            Variables[name] = value;
        }
    }
}
