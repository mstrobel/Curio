using Cursorial.Terminal.Stdio;

namespace Curio.Wire;

/// <summary>
/// Reads piped stdin DATA (`git branch | curio choose`) without ever touching <see cref="Console"/>'s
/// stream plumbing — on Unix the Console subsystem silently mutates termios, which would fight the
/// terminal session's raw mode (the framework's documented hazard). The pipe on fd 0 is read raw and
/// FULLY, before the session opens; the session reads keys from the controlling tty regardless.
/// </summary>
/// <remarks>
/// The cross-platform fd-0 handle resolution lives in the framework
/// (<see cref="StdioTransports.TryOpenRedirectedInput"/>) — on Windows the raw descriptor 0 is not a
/// valid kernel handle, so it must be resolved via <c>GetStdHandle</c>. Hand-rolling a
/// <c>SafeFileHandle(0)</c> here threw "Invalid handle" under redirected I/O on Windows.
/// </remarks>
public static class StdinFeed
{
    /// <summary>All stdin lines when stdin is redirected (trailing blank lines dropped); null when
    /// stdin is a terminal (nothing to feed — the tty belongs to the UI).</summary>
    public static IReadOnlyList<string>? TryReadLines()
    {
        using var stream = StdioTransports.TryOpenRedirectedInput();
        if (stream is null)
            return null; // a real terminal — no piped data to read

        using var reader = new StreamReader(stream);
        return ReadLines(reader);
    }

    /// <summary>The line-collection policy, separated from the stream acquisition so it is unit-testable:
    /// every line, with trailing blank lines dropped (a piped feed ends in a newline, which would
    /// otherwise surface as a spurious empty final item).</summary>
    internal static IReadOnlyList<string> ReadLines(TextReader reader)
    {
        var lines = new List<string>();
        while (reader.ReadLine() is { } line)
            lines.Add(line);
        while (lines.Count > 0 && lines[^1].Length == 0)
            lines.RemoveAt(lines.Count - 1);
        return lines;
    }
}
