// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

namespace SynDev.Endstack.VirtualMachine;

public class UserException(string message) : Exception
{
    public override string Message { get; } = message;

    public override string ToString() => $"UserException(Message={Message})";
}
