using Npgsql;
using Microsoft.AspNetCore.Mvc;
using Portfolioo.Models;
using System.Diagnostics;

namespace Portfolioo.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public async Task<IActionResult> Ping([FromServices] NpgsqlDataSource db)
        {
            var sw = System.Diagnostics.Stopwatch.StartNew();
            try
            {
                using var cts = new CancellationTokenSource(8000);
                await using var cmd = db.CreateCommand("select count(*) from portfolio.course");
                var n = await cmd.ExecuteScalarAsync(cts.Token);
                return Content($"OK: {n} courses in {sw.ElapsedMilliseconds} ms");
            }
            catch (Exception ex)
            {
                return Content($"FAILED after {sw.ElapsedMilliseconds} ms: {ex.GetType().Name}: {ex.Message}");
            }
        }

        public IActionResult Privacy()
        {
            return View();
        }
        public IActionResult NotFoundPage() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
