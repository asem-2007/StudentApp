using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentApp.Models;

namespace StudentApp.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index() => View();

    // T09 тесті үшін: Production режимінде әдейі қате туғызады (тек Admin рөлі).
    // Күтілетін нәтиже: пайдаланушыға қысқа хабарлама, Stack Trace көрсетілмейді, ал мәлімет журналға түседі.
    [Authorize(Roles = "Admin")]
    public IActionResult TestError()
    {
        throw new InvalidOperationException("Тест үшін әдейі жасалған қате (T09).");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        var requestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
        _logger.LogError("Қате беті ашылды. RequestId: {RequestId}", requestId);
        return View(new ErrorViewModel { RequestId = requestId });
    }
}
