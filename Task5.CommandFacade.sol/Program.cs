using System;
using System.Collections.Generic;


Console.WriteLine("Task5 AFTER (Command + Facade)");

var facade = new AnalyzerFacade();
facade.RunPipeline("function Main() { call Print(); }");


public class AstDocument
{
    public string Source { get; set; } = string.Empty;
}


public interface ICommand
{
    void Execute(AstDocument ast);
    string Description { get; }
}

public class InlineConstantCommand : ICommand
{
    public string Description => "InlineConstantCommand";

    public void Execute(AstDocument ast)
    {
        ast.Source = ast.Source.Replace("Print", "print");
    }
}

public class RenameSymbolCommand : ICommand
{
    public string Description => "RenameSymbolCommand";

    public void Execute(AstDocument ast)
    {
        ast.Source = ast.Source.Replace("Main", "main");
    }
}


public class CommandBus
{
    private readonly List<string> _log = new List<string>();

    public void Execute(ICommand command, AstDocument ast)
    {
        command.Execute(ast);
        _log.Add("[LOG] Executed: " + command.Description);
    }

    public List<string> GetLog()
    {
        return _log;
    }
}


public class AnalyzerFacade
{
    public void RunPipeline(string source)
    {
        var ast = new AstDocument { Source = source };
        var bus = new CommandBus();

        bus.Execute(new InlineConstantCommand(), ast);
        bus.Execute(new RenameSymbolCommand(), ast);

        Console.WriteLine("Result: " + ast.Source);
        Console.WriteLine("Command Log:");
        foreach (var entry in bus.GetLog())
        {
            Console.WriteLine("  " + entry);
        }
    }
}
