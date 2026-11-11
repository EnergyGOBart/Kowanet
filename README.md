## Synopsis

Provides the main website for the KoWaNet project, with information about the project, its partners and published results.

## Requirements

- .NET 10 (ASP.NET Core MVC)
- A database is not required.

## Deployment (Azure App Service, Linux)

- Runtime stack: .NET 10.
- Enable *HTTPS Only* on the web app; the app sends HSTS headers on HTTPS requests.
- Secrets are not stored in `appsettings.json`. Set them as app settings. On Linux use `__` instead of `:` in the names:
  - `Lettermint__ProjectToken` (a project sending token, `lm_...`)
  - `Storage__ConnectionString`
  - `APPLICATIONINSIGHTS_CONNECTION_STRING` (copy from the Application Insights resource; without it no telemetry is collected)

## Privacy

The site sets no cookies and loads no analytics script in the browser. Usage is measured on the server only (Application Insights request telemetry). Keep it that way:

- The contact form is protected against cross-site posts by checking request headers (`RequireSameOriginAttribute`), not by an antiforgery cookie.
- YouTube videos are embedded from `youtube-nocookie.com`.

## Contributors

Development: [Bart Roossien](bart.roossien@energygo.nl)
Project leader: [Wim van Helden](wim.vanhelden@energygo.nl)

## License

KoWaNet is a joined project of EnergyGO B.V., Delft University of Technology, Tri-Es Consultancy and Stichting Buiksloterham.

(c) 2018 KoWaNet
The website content (text, images, documents etc) is under copyright of the KoWaNet consortium.
The website software code is under copyright of EnergyGO B.V.
