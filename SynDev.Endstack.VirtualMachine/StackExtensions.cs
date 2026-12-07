// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

namespace SynDev.Endstack.VirtualMachine;

public static class StackExtensions
{
    public static List<T> PopN<T>(this Stack<T> stack, long amount)
    {
        if (stack.Count < amount) throw new InvalidOperationException($"Stack doesn't have enough items to pop {amount} items ({stack.Count} < {amount})");
        var list = new List<T>((int)amount);

        for (int i = 0; i < amount; i++)
        {
            var item = stack.Pop();
            list.Add(item);
        }

        return list;
    }

    public static List<object> PopWhileType(this Stack<object> stack, Type type)
    {
        var items = new List<object>();
        while (stack.TryPeek(out var top) && top != null && top.GetType() == type)
            items.Add(stack.Pop());
        return items;
    }

    public static T PopTypedOrThrow<T>(this Stack<object> stack)
    {
        var value = stack.Pop();
        return value is not T typed ? throw new InvalidOperationException($"Expected item on stack to be {typeof(T)} but was {value.GetType().Name}") : typed;
    }

    public static object PopTypeChecked(this Stack<object> stack, Type type)
    {
        var value = stack.Pop();
        return type != value.GetType() && type != typeof(object) ? throw new InvalidOperationException($"Expected item on stack to be {type.Name} but was {value.GetType().Name}") : value;
    }

}
