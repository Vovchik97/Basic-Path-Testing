using ControlWorkTest.Models;

namespace ControlWorkTest.Services;
public class FunctionService
{
    public (double result, string path) CalculateFunction(FunctionInput input)
    {
        string path = "";
        double result = 0;

        if (input.X < 0 && input.B != 0)
        {
            path = "x < 0, b ≠ 0";
            result = input.A * Math.Pow(input.X, 4) + input.B * Math.Pow(input.X, 2);
        }
        else if (input.X >= 0 && input.C != 0)
        {
            path = "x ≥ 0, c ≠ 0";
            result = (input.X + input.A) / input.C;
        }
        else
        {
            path = "Остальные случаи";
            result = (15 * input.X) / (input.C + 9);
        }

        return (result, path);
    }
}