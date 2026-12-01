// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Text;
using SynDev.Endstack.AST;

namespace SynDev.Endstack.VirtualMachine.Instructions;

public sealed class StringInstructions
{
    public class Join : IInstruction
    {
        public string Name { get; } = "StrJoin";

        public void Execute(InstructionCall call, FunctionContext context)
        {
            var args = context.Stack.PopN(context.Stack.Count);
            args.Reverse();

            var stringBuilder = new StringBuilder();
            foreach (var item in args)
            {
                stringBuilder.Append(item);
            }

            context.Stack.Push(stringBuilder.ToString());
        }
    }

    public class Length : IInstruction
    {
        public string Name { get; } = "StrLen";

        public void Execute(InstructionCall call, FunctionContext context)
        {
            var item = context.Stack.PopTypedOrThrow<string>();
            context.Stack.Push(item.Length);
        }
    }

    public class CharAt : IInstruction
    {
        public string Name { get; } = "StrCharAt";

        public void Execute(InstructionCall call, FunctionContext context)
        {
            var item = context.Stack.PopTypedOrThrow<string>();
            var index = call.GetParamTypedOrThrow<int>();
            context.Stack.Push(item[index]);
        }
    }

    public class ToStr : IInstruction
    {
        public string Name { get; } = "ToStr";

        public void Execute(InstructionCall call, FunctionContext context)
        {
            var item = context.Stack.Pop();
            context.Stack.Push(item.ToString()!);
        }
    }

    public class CharToInt : IInstruction
    {
        public string Name { get; } = "CharToInt";

        public void Execute(InstructionCall call, FunctionContext context)
        {
            var character = context.Stack.PopTypedOrThrow<char>();
            context.Stack.Push((int)character);
        }
    }
}
