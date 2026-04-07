using System;
using System.Collections.Generic;


Console.WriteLine("Task3 AFTER (Template Method)");

var strict = new StrictAnalyzer();
var relaxed = new RelaxedAnalyzer();

Console.WriteLine("Strict:  " + string.Join(", ", strict.Analyze("source")));
Console.WriteLine("Relaxed: " + string.Join(", ", relaxed.Analyze("source")));


public abstract class AnalyzerTemplate
{
    public List<string> Analyze(string source)
    {
        var log = new List<string>();
        Prepare(source, log);
        Walk(source, log);
        Validate(log);
        Report(log);
        return log;
    }

    protected abstract void Prepare(string source, List<string> log);
    protected abstract void Walk(string source, List<string> log);
    protected abstract void Validate(List<string> log);

    protected virtual void Report(List<string> log)
    {
        log.Add("report");
    }
}


public class StrictAnalyzer : AnalyzerTemplate
{
    protected override void Prepare(string source, List<string> log)
    {
        log.Add("prepare(strict)");
    }

    protected override void Walk(string source, List<string> log)
    {
        log.Add("walk(strict)");
    }

    protected override void Validate(List<string> log)
    {
        log.Add("validate(all rules)");
    }
}

public class RelaxedAnalyzer : AnalyzerTemplate
{
    protected override void Prepare(string source, List<string> log)
    {
        log.Add("prepare(relaxed)");
    }

    protected override void Walk(string source, List<string> log)
    {
        log.Add("walk(relaxed)");
    }

    protected override void Validate(List<string> log)
    {
        log.Add("validate(core rules)");
    }
}
