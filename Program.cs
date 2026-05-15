using System.Diagnostics;
using System.Reflection;
using System.Text;
using log4net;
using log4net.Config;
using McMaster.Extensions.CommandLineUtils;

namespace Translytic.Tool.Converter;

internal class Program
{
    private static readonly ILog Logger = LogManager.GetLogger(typeof(Program));

    public static async Task Main(string[] args)
    {
        var logRepository = LogManager.GetRepository(Assembly.GetExecutingAssembly());
        var logConfigPath = Path.Combine(AppContext.BaseDirectory, "log4net.config");
        XmlConfigurator.Configure(logRepository, new FileInfo(logConfigPath));
        var processName = Process.GetCurrentProcess().ProcessName;
        GlobalContext.Properties["pname"] = processName;
        GlobalContext.Properties["pid"] = Process.GetCurrentProcess().Id;
        Console.OutputEncoding = Encoding.UTF8;
        var exitCode = 0;

        Logger.Info($"{processName} -  started!");
        var stopWatch = Stopwatch.StartNew();
        try
        {
            await CommandLineApplication.ExecuteAsync<Runner>(args);
        }
        catch (AggregateException ae)
        {
            exitCode = -1;
            Logger.Error("One or more exceptions occurred:");

            foreach (var exception in ae.Flatten().InnerExceptions) Logger.Error(exception.ToString());
        }
        catch (Exception ex)
        {
            exitCode = -1;
            Logger.Error($"Exception occurred: {ex}");
        }
        finally
        {
            stopWatch.Stop();
        }

        Logger.Info(
            $"{processName} finished! Time taken: {(double)stopWatch.ElapsedMilliseconds / 1000:0.000} secs");
        Environment.ExitCode = exitCode;
    }
}