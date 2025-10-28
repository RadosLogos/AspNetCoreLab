using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AspNetCoreLab.WebUI.Pages.Errors;

public class _404Model : PageModel
{
    public string OriginalPath { get; set; }
    public void OnGet()
    {

        // Get the feature that contains the original path
        var statusCodeReExecuteFeature = HttpContext.Features.Get<IStatusCodeReExecuteFeature>();
        // The OriginalPath property will hold the path the user attempted to access.
        OriginalPath = statusCodeReExecuteFeature?.OriginalPath;

        Response.StatusCode = 404;
    }

    public void OnPost()
    {
        OnGet();
    }
}