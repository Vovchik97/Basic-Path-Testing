using ControlWorkTest.Models;
using ControlWorkTest.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ControlWorkTest.Pages;

public class IndexModel : PageModel
{
    private readonly TestingService _testingService;

    public IndexModel(TestingService testingService)
    {
        _testingService = testingService;
    }

    [BindProperty]
    public string TestType { get; set; } = "Random";

    [BindProperty]
    public int NumberOfTests { get; set; } = 10;

    [BindProperty]
    public int TestsPerCategory { get; set; } = 5;

    public List<TestResult> TestResults { get; set; } = new(); // ✅ Инициализация

    public void OnGet()
    {
        // Страница загружается без результатов
    }

    public IActionResult OnPost()
    {
        if (TestType == "Random")
        {
            TestResults = _testingService.RunRandomTests(NumberOfTests);
        }
        else if (TestType == "Targeted")
        {
            TestResults = _testingService.RunTargetedTests(TestsPerCategory);
        }

        return Page();
    }

    // Метод OnPostRunXUnitTests не используется на этой странице (он на /XUnitTests),
    // поэтому его можно удалить или оставить — он безвреден.
}