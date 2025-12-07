using ControlWorkTest.Models;

namespace ControlWorkTest.Services;
public class FaultyFunctionService
{
    public (double result, string path) CalculateFunctionWithErrors(FunctionInput input)
    {
        string path = "";
        double result = 0;

        // ОШИБКА 1: В первой ветке неправильная степень (x^2 вместо x^4)
        if (input.X < 0 && input.B != 0)
        {
            path = "x < 0, b ≠ 0";
            // ОШИБКА: используем x^2 вместо x^4
            result = input.A * Math.Pow(input.X, 2) + input.B * Math.Pow(input.X, 2);
        }
        // ОШИБКА 2: Во второй ветке неправильный знаменатель (c+9 вместо c)
        else if (input.X >= 0 && input.C != 0)
        {
            path = "x ≥ 0, c ≠ 0";
            // ОШИБКА: используем (c+9) вместо c
            result = (input.X + input.A) / (input.C + 9);
        }
        // ОШИБКА 3: В третьей ветке неправильная константа (5 вместо 15)
        else
        {
            path = "Остальные случаи";
            // ОШИБКА: используем 5 вместо 15
            result = (5 * input.X) / (input.C + 9);
        }

        return (result, path);
    }
}