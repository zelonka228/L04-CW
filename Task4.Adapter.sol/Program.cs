using System;
using System.Collections.Generic;


Console.WriteLine("Task4 AFTER (Adapter)");

var internalProvider = new InternalParser();
var externalProvider = new ExternalParserAdapter(new ThirdPartyParser());

var engine = new AnalyzerEngine();
Console.WriteLine(engine.BuildAstRoot(internalProvider, "code"));
Console.WriteLine(engine.BuildAstRoot(externalProvider, "code"));


public interface IAstProvider
{
    string Parse(string source);
}

public class InternalParser : IAstProvider
{
    public string Parse(string source) => "InternalMain";
}


public class ThirdPartyParser
{
    public string BuildTree(string text) => "ExternalMain";
}

public class ExternalParserAdapter : IAstProvider
{
    private readonly ThirdPartyParser _adaptee;

    public ExternalParserAdapter(ThirdPartyParser adaptee)
    {
        _adaptee = adaptee;
    }

    public string Parse(string source) => _adaptee.BuildTree(source);
}

public class AnalyzerEngine
{
    public string BuildAstRoot(IAstProvider provider, string source)
    {
        return provider.Parse(source);
    }
}
