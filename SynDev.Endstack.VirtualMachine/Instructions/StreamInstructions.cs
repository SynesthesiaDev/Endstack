// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using SynDev.Endstack.AST;
using SynDev.Endstack.Lexer;
using SynDev.Endstack.VirtualMachine.Extensions;

namespace SynDev.Endstack.VirtualMachine.Instructions;

public sealed class StreamInstructions
{
    public class FileExists : IInstruction
    {
        public string Name { get; } = "FileExists";

        public void Execute(InstructionCall call, FunctionContext context)
        {
            var path = context.Stack.PopTypedOrThrow<string>();
            context.Stack.Push(File.Exists(path));
        }
    }

    public class FileOpen : IInstruction
    {
        public string Name { get; } = "FileOpen";

        public void Execute(InstructionCall call, FunctionContext context)
        {
            var path = context.Stack.PopTypedOrThrow<string>();

            if (!File.Exists(path))
                throw new RuntimeException($"File with path {path} does not exist!");

            var arr = File.Open(path, FileMode.Open).ToByteArray();
            context.Stack.Push(new EndstackStream([..arr.RemoveBom()]));
        }
    }

    public class FileClose : IInstruction
    {
        public string Name { get; } = "FileClose";

        public void Execute(InstructionCall call, FunctionContext context)
        {
            var stream = context.Stack.PopTypedOrThrow<EndstackStream>();
            stream.Dispose();
        }
    }

    public class StreamRead : IInstruction
    {
        public string Name { get; } = "StreamRead";

        public void Execute(InstructionCall call, FunctionContext context)
        {
            var stream = context.Stack.PopTypedOrThrow<EndstackStream>();
            context.Stack.Push(stream.ReadByte());
        }
    }

    public class StreamPeek : IInstruction
    {
        public string Name { get; } = "StreamPeek";

        public void Execute(InstructionCall call, FunctionContext context)
        {
            var stream = context.Stack.PopTypedOrThrow<EndstackStream>();
            context.Stack.Push(stream.Peek());
        }
    }

}
