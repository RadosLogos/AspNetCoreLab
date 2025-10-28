using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AspNetCoreLab.WebUI.Pages.Errors;

public class _403Model : PageModel
{
    public string OriginalPath { get; set; }

    public void OnGet()
    {
        // Get the feature that contains the original path
        var statusCodeReExecuteFeature = HttpContext.Features.Get<IStatusCodeReExecuteFeature>();

        // The OriginalPath property will hold the path the user attempted to access.
        OriginalPath = statusCodeReExecuteFeature?.OriginalPath;

        // Ensure the correct 403 status code is returned
        Response.StatusCode = 403;
    }

    // Add OnPost to handle POST requests that result in a 403, if necessary.
    public void OnPost()
    {
        OnGet();
    }
}