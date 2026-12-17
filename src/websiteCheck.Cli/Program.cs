using Microsoft.Playwright;
using Deque.AxeCore.Playwright;

// URL from the command line otherwise an W3C demo page 
// Intentionally full of accessiblity issues perfect for testing 

string url = args.Length > 0
? args[0]
: "https://www.w3.org/WAI/demos/bad/before/home.html";

// Install Chromium (only slow at the first start)
Microsoft.Playwright.Program.Main(new[]{"install", "chromium"});

// Start a headless Browser 
using var playwright = await Playwright.CreateAsync();
await using var browser = await playwright.Chromium.LaunchAsync(
  new() {Headless = true});
var page = await browser.NewPageAsync();

// Load the page
Console.WriteLine($"Checking {url}...");
await page.GotoAsync(url);

// Run AxeCore on the page
var result = await page.RunAxe();

// Show the results
Console.WriteLine($"Found {result.Violations.Length} types of issues:\n");

foreach(var v in result.Violations)
{
  Console.WriteLine($"[{v.Impact}]{v.Help}");
  Console.WriteLine($"  Rule: {v.Id}, affected elements: {v.Nodes.Length}");
  Console.WriteLine($"  More info: {v.HelpUrl}\n");
}

Console.WriteLine("Summary:");

string[] levels = {"critical", "serious", "moderate", "minor"};

foreach (var level in levels)
{
  int count = result.Violations.Count(v => v.Impact == level);
  Console.WriteLine($"{level}: {count}");
}

foreach (var v in result.Violations)
{
    Console.WriteLine($"[{v.Impact}] {v.Help}");
    Console.WriteLine($"  Rule: {v.Id}, affected elements: {v.Nodes.Length}");
    Console.WriteLine($"  More info: {v.HelpUrl}");

    // show each affected HTML element (shortened if too long)
    foreach (var node in v.Nodes)
    {
        string html = node.Html.Length > 120
            ? node.Html[..120] + "..."
            : node.Html;
        Console.WriteLine($"    -> {html}");
    }

    Console.WriteLine();
}