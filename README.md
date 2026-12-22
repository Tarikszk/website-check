# website-check

A command-line tool that checks a web page for accessibility problems (WCAG, relevant for the German BFSG). Built with C#, Playwright and axe-core.

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Internet connection (Chromium is downloaded on the first run)

## Usage

```bash
git clone https://github.com/Tarikszk/website-check.git
cd website-check
dotnet run --project src/websiteCheck.Cli -- https://example.com
```

Without a URL, the tool checks the [W3C "before" demo page](https://www.w3.org/WAI/demos/bad/before/home.html), which contains accessibility errors on purpose.

## Output

1. Number of issue types found
2. Summary by severity: critical, serious, moderate, minor
3. Details per issue: rule, number of affected elements, help link and the affected HTML

## Limitations

Automated checks find only some accessibility problems. A page without findings is not automatically accessible or BFSG-compliant.

## License

See [LICENSE](LICENSE).
