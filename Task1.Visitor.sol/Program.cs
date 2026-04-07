using System;
using System.Collections.Generic;

var nodes = new List<IAstNode>();
nodes.Add(new FunctionNode("Main"));
nodes.Add(new CallNode("Print"));
nodes.Add(new CallNode("Log"));
nodes.Add(new LiteralNode("\"ok\""));

var visitor = new MetricsVisitor();

foreach (var node in nodes)
{
    node.Accept(visitor);
}

Console.WriteLine("Task1 AFTER (Visitor)");
foreach (var f in visitor.Findings)
{
    Console.WriteLine(f);
}
Console.WriteLine("Summary F=" + visitor.FunctionCount + ", C=" + visitor.CallCount + ", L=" + visitor.LiteralCount);

public interface IAstNode
{
    void Accept(IAstVisitor visitor);
}

public interface IAstVisitor
{
    void VisitFunctionNode(FunctionNode node);
    void VisitCallNode(CallNode node);
    void VisitLiteralNode(LiteralNode node);
}


public class FunctionNode : IAstNode
{
    public string Name { get; set; }
    public FunctionNode(string name) { Name = name; }
    public void Accept(IAstVisitor visitor) { visitor.VisitFunctionNode(this); }
}

public class CallNode : IAstNode
{
    public string Name { get; set; }
    public CallNode(string name) { Name = name; }
    public void Accept(IAstVisitor visitor) { visitor.VisitCallNode(this); }
}

public class LiteralNode : IAstNode
{
    public string Value { get; set; }
    public LiteralNode(string value) { Value = value; }
    public void Accept(IAstVisitor visitor) { visitor.VisitLiteralNode(this); }
}


public class MetricsVisitor : IAstVisitor
{
    public int FunctionCount = 0;
    public int CallCount = 0;
    public int LiteralCount = 0;
    public List<string> Findings = new List<string>();

    public void VisitFunctionNode(FunctionNode node)
    {
        FunctionCount++;
        Findings.Add("Function: " + node.Name);
    }

    public void VisitCallNode(CallNode node)
    {
        CallCount++;
        Findings.Add("Call: " + node.Name);
    }

    public void VisitLiteralNode(LiteralNode node)
    {
        LiteralCount++;
        Findings.Add("Literal: " + node.Value);
    }
}
