namespace ControlWorkTest.Models;
public class TestResult
{
    public FunctionInput Input { get; set; }
    public double ExpectedResult { get; set; }
    public double ActualResult { get; set; }
    public bool IsSuccessful { get; set; }
    public string Path { get; set; }
    public string TestMethod { get; set; }
    public string ReferencePath { get; set; }
    public string FaultyPath { get; set; }
}