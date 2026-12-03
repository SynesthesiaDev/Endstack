// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using SynDev.Endstack.AST;
using SynDev.Endstack.Lexer;

namespace SynDev.Endstack.VirtualMachine.Instructions;

public sealed class ArrayInstructions
{
    public class ArrayNew : IInstruction
    {
        public string Name { get; } = "ArrNew";

        public void Execute(InstructionCall call, FunctionContext context)
        {
            var size = context.Stack.PopTypedOrThrow<long>();
            var array = new object[size];
            context.Stack.Push(array);
        }
    }

    public class ArraySet : IInstruction
    {
        public string Name { get; } = "ArrSet";

        public void Execute(InstructionCall call, FunctionContext context)
        {
            var item = context.Stack.Pop();
            var index = context.Stack.PopTypedOrThrow<long>();
            var array = context.Stack.PopTypedOrThrow<object[]>();
            array[index] = item;
        }
    }

    public class ArrayGet : IInstruction
    {
        public string Name { get; } = "ArrGet";

        public void Execute(InstructionCall call, FunctionContext context)
        {
            var index = context.Stack.PopTypedOrThrow<long>();
            var array = context.Stack.PopTypedOrThrow<object[]>();

            var item = array.GetValue(index);

            if (item == null)
                throw new RuntimeException($"Index {index} is allocated but was never set", "Use 'ArrSet' with array, index and item on stack to set it");

            context.Stack.Push(array[index]);
        }
    }

    public class ArrayIsSet : IInstruction
    {
        public string Name { get; } = "ArrIsSet";

        public void Execute(InstructionCall call, FunctionContext context)
        {
            var index = context.Stack.PopTypedOrThrow<long>();
            var array = context.Stack.PopTypedOrThrow<object[]>();

            var item = array.GetValue(index);

            context.Stack.Push(item != null);
        }
    }


    public class ArrayLength : IInstruction
    {
        public string Name { get; } = "ArrLen";

        public void Execute(InstructionCall call, FunctionContext context)
        {
            var array = context.Stack.PopTypedOrThrow<object[]>();
            context.Stack.Push((long)array.Length);
        }
    }

    public class TempArraySortBy : IInstruction
    {
        public string Name { get; } = "TEMP_ArrSortBy";

        public void Execute(InstructionCall call, FunctionContext context)
        {
            Log.Warning("ArrSortBy method is temporary replacement for STD function and will be removed in the future");
            var descending = context.Stack.PopTypedOrThrow<bool>();
            var values = context.Stack.PopTypedOrThrow<object[]>();
            var keys = context.Stack.PopTypedOrThrow<object[]>();

            var count = Array.IndexOf(values, null);
            if (count < 0) count = values.Length;

            if (keys.Length < count)
                throw new RuntimeException("Keys array is shorter than the set part of the values array");

            try
            {
                Array.Sort(values, keys, 0, count);
            }
            catch (InvalidOperationException)
            {
                throw new RuntimeException("Cannot sort values of different types");
            }

            if (descending)
            {
                Array.Reverse(values, 0, count);
                Array.Reverse(keys, 0, count);
            }
        }
    }

    public class TempArraySort : IInstruction
    {
        public string Name { get; } = "TEMP_ArrSort";

        public void Execute(InstructionCall call, FunctionContext context)
        {
            Log.Warning("ArrSortBy method is temporary replacement for STD function and will be removed in the future");
            var descending = context.Stack.PopTypedOrThrow<bool>();
            var values = context.Stack.PopTypedOrThrow<object[]>();

            var count = Array.IndexOf(values, null);
            if (count < 0) count = values.Length;

            try
            {
                Array.Sort(values, 0, count);
            }
            catch (InvalidOperationException)
            {
                throw new RuntimeException("Cannot sort values of different types");
            }

            if (descending)
            {
                Array.Reverse(values, 0, count);
            }
        }
    }
}
