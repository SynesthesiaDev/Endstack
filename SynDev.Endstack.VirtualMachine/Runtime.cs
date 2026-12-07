// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using SynDev.Endstack.AST;
using SynDev.Endstack.Lexer;
using SynDev.Endstack.VirtualMachine.Extensions;
using SynDev.Endstack.VirtualMachine.Instructions;
using Synesthesia.Utils.Extensions;
using Synesthesia.Utils.Profiler;

namespace SynDev.Endstack.VirtualMachine;

public class Runtime
{
    public static readonly Dictionary<string, IInstruction> INSTRUCTION_SET = new Dictionary<string, IInstruction>();

    public readonly AbstractSyntaxTree Program;

    public readonly Dictionary<string, FuncDefinition> NamedProgram = [];

    public readonly List<string> AlreadyImported = [];

    private readonly Dictionary<string, string> builtInImports = [];

    public readonly Dictionary<string, object> GlobalVariables = [];

    public static Runtime FromFile(string filePath)
    {
        var file = File.ReadAllText(filePath);
        var profiler = Timings.RentAndPush();

        var tokens = Lexer.Lexer.From(file, filePath);
        Log.ServiceTime($"Lexer", profiler.Stop());

        profiler.Reset();
        profiler.Start();
        var abstractSyntaxTree = AstBuilder.From(tokens);
        Log.ServiceTime("AST Builder", profiler.Stop());

        profiler.PopAndReturn();
        var runtime = new Runtime(abstractSyntaxTree);
        return runtime;
    }

    public Runtime(AbstractSyntaxTree program)
    {
        var profiler = Timings.RentAndPush();

        Program = program;
        var type = typeof(IInstruction);

        if (INSTRUCTION_SET.Count != 0) return;

        var types = AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(s => s.GetTypes())
            .Where(p => type.IsAssignableFrom(p) && p.IsClass);

        foreach (var instructionClass in types)
        {
            var instance = (IInstruction)Activator.CreateInstance(instructionClass)!;
            INSTRUCTION_SET[instance.Name] = instance;
        }

        Log.ServiceTime($"Import instructions", profiler.PopAndReturn());
    }

    public void Run()
    {
        var profiler = Timings.RentAndPush();
        foreach (var def in Program.Functions) NamedProgram[def.Name] = def;

        var bundledResources = typeof(Runtime).Assembly.GetBundledResources("SynDev.Endstack.VirtualMachine.Bundled");
        foreach (var (name, stream) in bundledResources)
        {
            if (name.EndsWith(".ends"))
            {
                builtInImports[name] = stream.ReadString();
            }
        }

        if (Program.Imports.IsNotEmpty()) importRecursive(Program.Imports);

        var main = NamedProgram.GetOrNull("Main");
        if (main == null)
        {
            Log.GeneralException($"You have no Main.. silly");
            return;
        }

        RunFunction(main);
        Log.ServiceTime("Runtime", profiler.PopAndReturn());
    }

    private void import(string name)
    {
        if(AlreadyImported.Contains(name)) return;
        if (builtInImports.TryGetValue(name, out var assemblyResource))
        {
            parseImported(name, assemblyResource);
        }
        else
        {
            if (!File.Exists(name))
            {
                Log.GeneralException($"File {name} does not exist and cannot be imported!");
                return;
            }

            var contents = File.ReadAllText(name);
            parseImported(name, contents);
        }
    }

    private void importRecursive(List<string> imports)
    {
        foreach (var file in imports) import(file);
    }

    private void parseImported(string name, string contents)
    {
        if (AlreadyImported.Contains(name)) return;

        var time = Timings.RentAndPush();
        var tokens = Lexer.Lexer.From(contents, name);
        var ast = AstBuilder.From(tokens);

        foreach (var imported in ast.Functions) NamedProgram[imported.Name] = imported;
        AlreadyImported.Add(name);

        Log.ServiceTime($"Import {name}", time.PopAndReturn());

        if (ast.Imports.IsNotEmpty()) importRecursive(ast.Imports);
    }

    public static void RunInstructionBlock(List<IInstructionCall> instructions, FunctionContext context)
    {
        foreach (var call in instructions.TakeWhile(_ => !context.Halted))
        {
            context.Current = call;
            try
            {
                switch (call)
                {
                    case ConditionalInstructions conditional:
                    {
                        var condition = context.Stack.PopTypedOrThrow<bool>();
                        RunInstructionBlock(condition ? conditional.True : conditional.False, context);
                        break;
                    }
                    case InstructionCall normalCall:
                    {
                        var instruction = INSTRUCTION_SET.GetOrNull(normalCall.Name);
                        if (instruction == null) throw new InvalidOperationException($"No instruction with name {normalCall.Name} found");
                        instruction.Execute(normalCall, context);
                        break;
                    }

                    case WhileInstructions whileInst:
                    {
                        while (true)
                        {
                            RunInstructionBlock(whileInst.While, context);
                            if (!context.Stack.PopTypedOrThrow<bool>())
                            {
                                break;
                            }

                            RunInstructionBlock(whileInst.Do, context);
                        }

                        break;
                    }

                    case ForInstructions forInst:
                    {
                        var upper = context.Stack.PopTypedOrThrow<long>();
                        for (long i = 0; i < upper; i++)
                        {
                            if (forInst.Variable != null)
                                context.StoreVariable(forInst.Variable, i);
                            else
                                context.Stack.Push(i);

                            RunInstructionBlock(forInst.Instructions, context);
                        }

                        break;
                    }

                    case EachInstructions eachInst:
                    {
                        var array = context.Stack.PopTypedOrThrow<object[]>();

                        foreach (var o in array)
                        {
                            if (eachInst.Variable != null)
                                context.StoreVariable(eachInst.Variable, o);
                            else
                                context.Stack.Push(o);

                            RunInstructionBlock(eachInst.Instructions, context);
                        }
                        break;
                    }

                }
            }
            catch (Exception e)
            {
                if (e is RuntimeException re)
                    Log.RuntimeError(e.Message, context.Function.Name, instructions.IndexOf(call) + 1, re.HowToFix);
                else
                    Log.RuntimeError(e.Message, context.Function.Name, instructions.IndexOf(call) + 1, null);

                Console.WriteLine(e.ToString());

                Environment.Exit(e.HResult);
            }
        }
    }

    public FunctionContext RunFunction(FuncDefinition func, FunctionContext? calleeContext = null)
    {
        var context = new FunctionContext
        {
            Halted = false,
            Runtime = this,
            Function = func
        };

        if (calleeContext != null)
        {
            var passedItems = new object[func.Arguments.Length];

            // last declared param is on top of the stack, so pop from the end
            for (var i = func.Arguments.Length - 1; i >= 0; i--)
            {
                var arg = func.Arguments[i];

                if (arg.VarArg)
                {
                    var available = Math.Max(0, calleeContext.Stack.Count - i);
                    var items = new List<object>();

                    if (arg.Type == TypeDef.ANY)
                    {
                        while (items.Count < available)
                            items.Add(calleeContext.Stack.Pop());
                    }
                    else
                    {
                        while (items.Count < available
                               && calleeContext.Stack.TryPeek(out var top)
                               && top != null
                               && top.GetType() == arg.Type.Type)
                            items.Add(calleeContext.Stack.Pop());
                    }

                    items.Reverse();
                    passedItems[i] = items.ToArray();
                }
                else
                {
                    passedItems[i] = arg.Type == TypeDef.ANY
                        ? calleeContext.Stack.Pop()
                        : calleeContext.Stack.PopTypeChecked(arg.Type.Type);
                }
            }

            foreach (var item in passedItems)
                context.Stack.Push(item);
        }

        RunInstructionBlock([.. func.Instructions], context);

        return context;
    }
}
