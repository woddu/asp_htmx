using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using asp_htmx.Models;
using Microsoft.Extensions.Caching.Memory;
using asp_htmx.Data.DTO.Product;
using asp_htmx.Data.DTO.Product.Attribute;
using asp_htmx.Data.DTO.Schedule;

namespace asp_htmx.Controllers;

public class HomeController(IMemoryCache cache) : BaseController
{
    private readonly IMemoryCache _cache = cache;

    private List<ProductDTO> Products
    { 
        get => _cache.GetOrCreate("products", entry =>
            {
                return new List<ProductDTO>
                {
                    new(0, "Product 1", 100),
                    new(1, "Product 2", 200),
                    new(2, "Product 3", 300),
                    new(3, "Product 4", 400),
                    new(4, "Product 5", 500),
                    new(5, "Product 6", 600),
                    new(6, "Product 7", 700),
                    new(7, "Product 8", 800),
                    new(8, "Product 9", 900),
                    new(9, "Product 10", 1000),
                    new(10, "Product 11", 1100),
                    new(11, "Product 12", 1200),
                };
            })!;

        set => _cache.Set("products", value);
    }

    private List<ScheduleDTO> Schedules
    { 
        get => _cache.GetOrCreate("schedules", entry =>
            {
                return new List<ScheduleDTO>
                {
                    new(0, "Schedule 1", DateTime.Today.AddHours(8), DateTime.Today.AddHours(9)),
                    new(1, "Schedule 2", DateTime.Today.AddHours(9), DateTime.Today.AddHours(10)),
                    new(2, "Schedule 3", DateTime.Today.AddHours(13), DateTime.Today.AddHours(14)),
                    new(3, "Schedule 4", DateTime.Today.AddHours(14), DateTime.Today.AddHours(15)),
                };
            })!;

        set => _cache.Set("schedules", value);
    }

    public IActionResult Index(string search, int page = 1, int pageSize = 10)
    {
        var results = string.IsNullOrWhiteSpace(search)
            ? Products
            : Products
                .Where(p => p.Name.Contains(search, StringComparison.OrdinalIgnoreCase))
                .OrderBy(p => p.Name)
                .ToList();
                
        var totalItems = results.Count;
        var pagedData = results
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        ViewBag.Search = search;
        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = (int)Math.Ceiling((double)totalItems / pageSize);

        return HtmxOrView("Partials/_ProductTable", "Index", pagedData);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    public IActionResult Cards()
    {
        return View(Products);
    }

    [HttpPost]
    public IActionResult Reorder(List<int> ids)
    {
        var newList = ids
            .Select((id, index) =>
            {
                var product = Products.First(p => p.Id == id);
                return new ProductDTO(id, product.Name, product.Price);
            })
            .ToList();

        Products = newList;
        
        Response.Headers.Append("HX-Trigger", "{\"showToast\":{\"message\":\"Reordered successfully!\"}}");

        return HtmxOrView("Partials/_ProductCards", "Cards", Products);
    }

    public IActionResult ProductAttributes(string search)
    {
        List<ProductAttributeDTO> attributes =
        [
            new ProductAttributeDTO(1, "Red"),
            new ProductAttributeDTO(2, "Green"),
            new ProductAttributeDTO(3, "Blue"),
        ];

        var filtered = string.IsNullOrWhiteSpace(search)
        ? attributes
        : attributes
            .Where(a => a.Name.Contains(search, StringComparison.OrdinalIgnoreCase))
            .ToList();

        return HtmxOrView("Partials/_ProductAttributes", "Cards", filtered, Products);
    }

    public IActionResult ScheduleEditor()
    {
        return View(Schedules);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
