using System.Diagnostics;

namespace Amber.Dotnet
{
    public static class ProcessExtensions
    {
        public static async Task WaitForExitAsync(this Process process)
        {
            var tcs = new TaskCompletionSource<bool>();
            process.EnableRaisingEvents = true;
            process.Exited += (sender, e) => tcs.SetResult(true);
            await tcs.Task;
        }
    }
}