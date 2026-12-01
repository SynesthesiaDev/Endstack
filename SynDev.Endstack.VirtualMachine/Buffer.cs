// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using Synesthesia.Utils.Extensions;

namespace SynDev.Endstack.VirtualMachine;

public class Buffer
{
    private readonly List<object> backing = [];

    public object FirstOrThrow() => backing.IsEmpty() ? throw new InvalidOperationException("Buffer is empty") : backing.First();

    public object ReadFirstOrThrow()
    {
        var item = FirstOrThrow();
        backing.Remove(item);

        return item;
    }

    public T FirstTypedOrThrow<T>()
    {
        var first = FirstOrThrow();
        return first is not T typed ? throw new InvalidOperationException($"Expected first to be {typeof(T).Name} but was {first.GetType().Name}") : typed;
    }

    public void Add(object item) => backing.Add(item);

    public void AddAll(List<object> all)
    {
        backing.AddRange(all);
    }

    public List<object> All() => backing;

    public List<T> GetAllAs<T>()
    {
        var ret = new List<T>();

        foreach (object item in backing)
        {
            if (item is not T typed) throw new InvalidOperationException($"Expected all items in Buffer to be {typeof(T).Name} but one of the items was {item.GetType().Name}");
            ret.Add(typed);
        }

        return ret;
    }

    public List<object> ReadN(long amount)
    {
        if (backing.Count < amount) throw new InvalidOperationException($"Tried to get {amount} of items from buffer but buffer only has {backing.Count}");
        var ret = new List<object>();
        for (long i = 0; i < amount; i++)
        {
            var item = backing.Last();
            backing.Remove(item);
            ret.Add(item);
        }

        return ret;
    }

    public void Clear() => backing.Clear();
}
