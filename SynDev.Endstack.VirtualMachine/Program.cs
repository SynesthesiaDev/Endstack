using SynDev.Endstack.AST;
using SynDev.Endstack.Lexer;
using Synesthesia.Utils.Profiler;

namespace SynDev.Endstack.VirtualMachine;

internal class Program
{
    private const string file_path = "test.ends";

    private static void Main(string[] args)
    {
        var file = File.ReadAllText(file_path);
        var profiler = Timings.RentAndPush();

        var tokens = Lexer.Lexer.From(file, file_path);
        Log.ServiceTime($"Lexer", profiler.Stop());

        profiler.Reset();
        profiler.Start();
        var abstractSyntaxTree = AstBuilder.From(tokens);
        Log.ServiceTime("AST Builder", profiler.Stop());

        profiler.Reset();
        profiler.Start();
        var runtime = new Runtime(abstractSyntaxTree);
        runtime.Run();
        Log.ServiceTime("Runtime", profiler.PopAndReturn());
    }
}
