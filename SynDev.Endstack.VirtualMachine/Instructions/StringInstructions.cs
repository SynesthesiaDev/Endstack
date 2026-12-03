// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Text;
using SynDev.Endstack.AST;
using Synesthesia.Utils.Extensions;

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
            context.Stack.Push((long)item.Length);
        }
    }

    public class CharAt : IInstruction
    {
        public string Name { get; } = "StrCharAt";

        public void Execute(InstructionCall call, FunctionContext context)
        {
            var index = context.Stack.PopTypedOrThrow<long>();
            var item = context.Stack.PopTypedOrThrow<string>();
            context.Stack.Push(item[(int)index]);
        }
    }

    public class ToStr : IInstruction
    {
        public string Name { get; } = "ToStr";

        public void Execute(InstructionCall call, FunctionContext context)
        {
            var item = context.Stack.Pop();
            string text;
            if (item is ICollection<object> c)
            {
                text = c.ToListString();
            }
            else
            {
                text = item.ToString()!;
            }
            context.Stack.Push(text);
        }
    }

    public class CharToInt : IInstruction
    {
        public string Name { get; } = "CharToInt";

        public void Execute(InstructionCall call, FunctionContext context)
        {
            var character = context.Stack.PopTypedOrThrow<char>();
            context.Stack.Push((long)character);
        }
    }

    public class IntToChar : IInstruction
    {
        public string Name { get; } = "IntToChar";

        public void Execute(InstructionCall call, FunctionContext context)
        {
            var character = context.Stack.PopTypedOrThrow<long>();
            context.Stack.Push((char)character);
        }
    }

    public class ParseInt : IInstruction
    {
        public string Name { get; } = "ParseInt";

        public void Execute(InstructionCall call, FunctionContext context)
        {
            var num = context.Stack.PopTypedOrThrow<string>();
            context.Stack.Push(long.Parse(num));
        }
    }

}
