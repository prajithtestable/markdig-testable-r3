using System.Diagnostics;
using System.IO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace Markdig.WebApp;

/// <summary>Ledger endpoints of the accounting fixture: request values reach SQL, a process, a file path and a redirect
/// on purpose, so the taint rules of the security tools have sources and sinks.</summary>
public class LedgerController : Controller
{
    private const string ConnectionString = "Server=db.internal.example.com;Database=ledger;User Id=ledger_app;";

    [HttpGet]
    [Route("ledger/balance")]
    public IActionResult Balance([FromQuery] string customer)
    {
        using (var connection = new SqlConnection(ConnectionString))
        {
            connection.Open();
            var command = new SqlCommand("SELECT SUM(amount) FROM ledger WHERE customer = '" + customer + "'", connection);
            return Ok(command.ExecuteScalar());
        }
    }

    [HttpPost]
    [Route("ledger/export")]
    public IActionResult Export([FromQuery] string folder)
    {
        Process process = Process.Start("tar", "-czf export.tgz " + folder);
        process.WaitForExit();
        return Ok(process.ExitCode);
    }

    [HttpGet]
    [Route("ledger/template")]
    public IActionResult Template([FromQuery] string name)
    {
        return Content(System.IO.File.ReadAllText(Path.Combine("/srv/templates", name)));
    }

    [HttpGet]
    [Route("ledger/done")]
    public IActionResult Done([FromQuery] string returnUrl)
    {
        return Redirect(returnUrl);
    }
}
