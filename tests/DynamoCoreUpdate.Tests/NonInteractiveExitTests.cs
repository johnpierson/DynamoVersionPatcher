using System.Diagnostics;

public class NonInteractiveExitTests
{
    // Launches the real app with stdin redirected, as a script would. The unknown --host makes it
    // abort before the admin check or any file write, whether or not Autodesk hosts are installed.
    [Fact]
    public void Abort_with_redirected_stdin_exits_1_instead_of_crashing()
    {
        var psi = new ProcessStartInfo("dotnet")
        {
            RedirectStandardInput  = true,
            RedirectStandardOutput = true,
            RedirectStandardError  = true,
        };
        psi.ArgumentList.Add(Path.Combine(AppContext.BaseDirectory, "DynamoCoreUpdate.dll"));
        psi.ArgumentList.Add("--host");
        psi.ArgumentList.Add("__no_such_host__");
        psi.ArgumentList.Add("--install-dir");
        psi.ArgumentList.Add(Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N")));

        using var p = Process.Start(psi)!;
        p.StandardInput.Close();
        var stdout = p.StandardOutput.ReadToEndAsync();
        string stderr = p.StandardError.ReadToEnd();
        Assert.True(p.WaitForExit(60_000), "app did not exit");

        Assert.DoesNotContain("Unhandled exception", stderr);
        Assert.Equal(1, p.ExitCode);
        Assert.Contains("ERROR:", stdout.Result);
    }
}
