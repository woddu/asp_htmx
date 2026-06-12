using Microsoft.AspNetCore.Mvc;

namespace asp_htmx.Controllers;

public abstract class BaseController : Controller
{
    protected bool IsHtmx => Request.Headers["HX-Request"] == "true";
    protected bool IsBoosted => Request.Headers["HX-Boosted"] == "true";

    protected IActionResult HtmxOrView(string partialView, string view, object sharedModel, object? viewModel = null)
    {
        if (IsHtmx && !IsBoosted)
        {
            return PartialView(partialView, sharedModel);
        }

        if (viewModel != null)
        {
            return View(view, viewModel);
        }

        return View(view, sharedModel);
    }
}