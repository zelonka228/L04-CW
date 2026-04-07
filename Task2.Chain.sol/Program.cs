using System;
using System.Collections.Generic;


var context = new AstContext(
    FunctionCount: 0,
    HasForbiddenCall: true,
    MaxDepth: 9);

Console.WriteLine("Task2 AFTER (Chain of Responsibility)");

Console.WriteLine("--- FailFast Policy ---");
var failFastEngine = ValidationEngineBuilder.BuildChain(ValidationPolicy.FailFast);
var failFastResults = failFastEngine.Handle(context);
Console.WriteLine(string.Join(" | ", failFastResults));

Console.WriteLine("--- Accumulate Policy ---");
var accumulateEngine = ValidationEngineBuilder.BuildChain(ValidationPolicy.Accumulate);
var accumulateResults = accumulateEngine.Handle(context);
Console.WriteLine(string.Join(" | ", accumulateResults));

public record AstContext(int FunctionCount, bool HasForbiddenCall, int MaxDepth);

public enum ValidationPolicy { FailFast, Accumulate }

public interface IValidationHandler
{
    IValidationHandler SetNext(IValidationHandler next);
    List<string> HandleFailFast(AstContext context);
    List<string> HandleAccumulate(AstContext context);
}

public abstract class ValidationHandlerBase : IValidationHandler
{
    private IValidationHandler? _next;

    public IValidationHandler SetNext(IValidationHandler next)
    {
        _next = next;
        return next;
    }

    public List<string> HandleFailFast(AstContext context)
    {
        var diagnostics = Check(context);
        if (diagnostics.Count > 0)
            return diagnostics;
        return _next?.HandleFailFast(context) ?? new List<string>();
    }

    public List<string> HandleAccumulate(AstContext context)
    {
        var all = new List<string>(Check(context));
        if (_next != null)
            all.AddRange(_next.HandleAccumulate(context));
        return all;
    }

    protected abstract List<string> Check(AstContext context);
}


public class FunctionCountHandler : ValidationHandlerBase
{
    protected override List<string> Check(AstContext context)
    {
        var diagnostics = new List<string>();
        if (context.FunctionCount < 1)
            diagnostics.Add("Too few functions.");
        return diagnostics;
    }
}

public class ForbiddenCallCheckHandler : ValidationHandlerBase
{
    protected override List<string> Check(AstContext context)
    {
        var diagnostics = new List<string>();
        if (context.HasForbiddenCall)
            diagnostics.Add("Forbidden call detected.");
        return diagnostics;
    }
}

public class DepthCheckHandler : ValidationHandlerBase
{
    protected override List<string> Check(AstContext context)
    {
        var diagnostics = new List<string>();
        if (context.MaxDepth > 5)
            diagnostics.Add("Depth is too high.");
        return diagnostics;
    }
}


public class ValidationEngine
{
    private readonly IValidationHandler _head;
    private readonly ValidationPolicy _policy;

    public ValidationEngine(IValidationHandler head, ValidationPolicy policy)
    {
        _head = head;
        _policy = policy;
    }

    public List<string> Handle(AstContext context)
    {
        return _policy == ValidationPolicy.FailFast
            ? _head.HandleFailFast(context)
            : _head.HandleAccumulate(context);
    }
}

public static class ValidationEngineBuilder
{
    public static ValidationEngine BuildChain(ValidationPolicy policy)
    {
        var funcHandler = new FunctionCountHandler();
        var forbiddenHandler = new ForbiddenCallCheckHandler();
        var depthHandler = new DepthCheckHandler();

        funcHandler.SetNext(forbiddenHandler).SetNext(depthHandler);

        return new ValidationEngine(funcHandler, policy);
    }
}
