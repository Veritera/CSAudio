using System.Diagnostics;

namespace CSAudio.SDK.Tests;

public sealed class NativeActivationTests
{
    [Test]
    public async Task NativeAotFixture_ActivatesThroughCom(CancellationToken cancellationToken)
    {
        string assets = Path.Combine(AppContext.BaseDirectory, "native-activation");
        string runner = Path.Combine(assets, "runner", "CSAudio.NativeActivation.exe");
        string fixture = Path.Combine(assets, "fixture", "CSAudio.NativeActivation.Fixture.dll");

        await Assert.That(File.Exists(runner)).IsTrue()
            .Because($"Activation runner missing at '{runner}'. Build the test project first.");
        await Assert.That(File.Exists(fixture)).IsTrue()
            .Because($"NativeAOT fixture missing at '{fixture}'. Build the test project first.");

        ProcessStartInfo startInfo = new(runner)
        {
            UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true
        };
        startInfo.ArgumentList.Add(fixture);

        using Process process = Process.Start(startInfo)
                                ?? throw new InvalidOperationException("Could not start the native activation runner.");
        Task<string> stdout = process.StandardOutput.ReadToEndAsync(cancellationToken);
        Task<string> stderr = process.StandardError.ReadToEndAsync(cancellationToken);

        using CancellationTokenSource timeout =
            CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromMinutes(1));

        try
        {
            await process.WaitForExitAsync(timeout.Token);
        }
        catch (OperationCanceledException)
        {
            if (!process.HasExited)
            {
                process.Kill(entireProcessTree: true);
            }

            cancellationToken.ThrowIfCancellationRequested();
            throw new TimeoutException("The native activation runner exceeded its one-minute timeout.");
        }

        string output = await stdout;
        string errors = await stderr;
        await Assert.That(process.ExitCode).IsEqualTo(0)
            .Because($"Native activation exited with code {process.ExitCode}.{Environment.NewLine}{output}{errors}");
    }
}