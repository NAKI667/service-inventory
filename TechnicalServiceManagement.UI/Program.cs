using TechnicalServiceManagement.Business;

namespace TechnicalServiceManagement.UI;

static class Program
{
    [STAThread]
    static int Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        bool verify = args.Contains("--verify");
        bool demo = verify || args.Contains("--demo") ||
            File.Exists(Path.Combine(AppContext.BaseDirectory, "demo.mode"));
        string file = verify ? $"check-{Guid.NewGuid():N}.db" :
            demo ? "demo.db" : "technical-service-management.db";
        string database = Path.Combine(AppContext.BaseDirectory, "AppData", file);
        ApplicationBootstrapper.InitializeDatabase(database);
        if (demo) Demo.Seed();

        using var form = new Warehouse(demo);
        if (verify)
        {
            form.StartPosition = FormStartPosition.Manual;
            form.Location = new Point(-8000,-8000);
            form.ShowInTaskbar = false;
            form.Shown += (_,_) => form.BeginInvoke(() =>
            {
                try
                {
                    Verification.Run(form, args.Contains("--screenshots"));
                    Environment.ExitCode = 0;
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine(ex);
                    Environment.ExitCode = 1;
                }
                finally { form.Close(); }
            });
        }
        Application.Run(form);
        if (verify)
        {
            Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
            File.Delete(database);
        }
        return Environment.ExitCode;
    }
}
