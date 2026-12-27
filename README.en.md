# Technical Service Management

[Türkçe](README.md)

The shelf, work orders, replenishment and history start in Turkish with a black theme. Use the toolbar to switch to English or light mode. The records, customer, service request and inventory forms follow the same language and theme. User-entered text is preserved.

Run `dotnet run --project TechnicalServiceManagement.UI -- --demo` for sample data or use `--verify` for an isolated UI and database check. Extract the complete review ZIP to a writable folder and keep `demo.mode` beside `TechnicalServiceManagement.UI.exe`. Requires .NET 9 Desktop Runtime on Windows. Demo changes persist in `AppData/demo.db`.

A Windows desktop application for electronic repair shops. It brings customer records, repair requests, service costs, and spare-parts inventory into one workflow.

- Register customers and devices, open repair requests, and update their status.
- Record repair operations and assign spare parts to a request. Assigning parts reduces available stock.
- Review open requests and low-stock items from the dashboard.


![Sample inventory and parts shelf](screenshot.png)

## Stack

C#, .NET 9, Windows Forms, Entity Framework Core 9.0.4, and SQLite. The solution separates the UI, business rules, and data access into three projects.

## Run locally

Install the .NET 9 SDK on Windows and run this from the repository root.

```powershell
dotnet build -c Release
dotnet run --project TechnicalServiceManagement.UI -- --demo
dotnet run --project TechnicalServiceManagement.UI -- --verify
```

The verification command checks duplicate consumption of the last item, stale writes, replenishment and audit entries in a temporary SQLite database. It checks that each issue retains its original unit price and that adding an operation cannot reopen a closed order. It opens all four record forms in both languages. Exit code 0 indicates success.

Assign the single SSD in bin B-01 to an open order. A second attempt leaves the quantity at zero without creating another log entry. Restock to six units. Three units or fewer trigger a low stock warning. New stock codes default to a target of ten.

Without the demo flag or marker, the app creates `AppData/technical-service-management.db` in its output directory on first launch.

[Project planning](docs/TechnicalServiceManagement_ProjectPlanning.md) · [Use cases](docs/use-case-diagram.svg) · [Form navigation](docs/form-navigation-diagram.svg)

## License

Code and documentation are available under the [MIT License](LICENSE). Third-party components retain their own licenses.
