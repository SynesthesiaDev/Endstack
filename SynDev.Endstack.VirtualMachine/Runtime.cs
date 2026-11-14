// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using SynDev.Endstack.AST;
using SynDev.Endstack.Lexer;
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

    public Runtime(AbstractSyntaxTree program)
    {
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
    }

    public void Run()
    {
        foreach (var def in Program.Functions) NamedProgram[def.Name] = def;

        if (Program.Imports.IsNotEmpty()) importFromFile(this, Program.Imports);

        var main = NamedProgram.GetOrNull("Main");
        if (main == null)
        {
            Log.GeneralException($"You have no Main.. silly");
            return;
        }

        RunFunction(main);
    }

    private static void importFromFile(Runtime runtime, List<string> imports)
    {
        foreach (var import in imports)
        {
            if(runtime.AlreadyImported.Contains(import)) continue;

            if (!File.Exists(import))
            {
                Log.GeneralException($"File {import} does not exist and cannot be imported!");
                return;
            }

            var file = File.ReadAllText(import);
            var time = Timings.RentAndPush();

            var tokens = Lexer.Lexer.From(file, import);
            var ast = AstBuilder.From(tokens);
            foreach (var imported in ast.Functions) runtime.NamedProgram[imported.Name] = imported;
            Log.ServiceTime($"Import {import}", time.PopAndReturn());

            if (ast.Imports.IsNotEmpty()) importFromFile(runtime, ast.Imports);
        }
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
                            context.Stack.Push(i);
                            RunInstructionBlock(forInst.Instructions, context);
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
            context.InBuffer.Clear();
            context.InBuffer.AddAll(calleeContext.ArgsBuffer.All());
        }

        RunInstructionBlock([.. func.Instructions], context);

        return context;
    }
}
