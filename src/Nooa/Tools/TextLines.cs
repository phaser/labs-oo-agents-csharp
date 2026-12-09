// SPDX-FileCopyrightText: Copyright (c) 2026, NVIDIA CORPORATION & AFFILIATES. All rights reserved.
// SPDX-FileCopyrightText: Copyright (c) 2026 Cristian Bidea
// SPDX-License-Identifier: Apache-2.0
// Ported from: src/nooa/tools/shell_tools.py, src/nooa/tools/_bounded_io.py

using System.Runtime.CompilerServices;
using System.Text;

namespace Nooa.Tools;

/// <summary>Reads, writes and splits text files the way the shell tools expect.</summary>
internal static class TextLines
{
    private static readonly UTF8Encoding _strictUtf8 = new(false, true);

    /// <summary>
    /// Reads a UTF-8 file with universal newlines: a CRLF or a lone CR becomes LF, like Python text mode.
    /// A byte order mark stays in the text as a character. Invalid UTF-8 throws.
    /// </summary>
    public static async Task<string> ReadAsync(string path, int maxBytes, CancellationToken cancellationToken)
    {
        using var file = File.OpenRead(path);
        if (file.CanSeek && file.Length > maxBytes)
        {
            throw TooLarge(path, maxBytes);
        }

        using var bytes = new MemoryStream();
        var buffer = new byte[8192];
        int read;
        while ((read = await file.ReadAsync(buffer, cancellationToken).ConfigureAwait(false)) > 0)
        {
            if (bytes.Length + read > maxBytes)
            {
                throw TooLarge(path, maxBytes);
            }

            bytes.Write(buffer, 0, read);
        }

        return _strictUtf8.GetString(bytes.GetBuffer(), 0, (int)bytes.Length).Replace("\r\n", "\n", StringComparison.Ordinal).Replace('\r', '\n');
    }

    private static ShellToolException TooLarge(string path, int maxBytes) =>
        new($"'{path}' exceeds the {maxBytes}-byte file limit. Read a line range or increase ShellOptions.MaxFileBytes.");

    /// <summary>Streams LF-terminated lines, normalizing CRLF and CR across buffer boundaries.</summary>
    public static async IAsyncEnumerable<string> EnumerateAsync(
        string path, int maxLineChars, [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        using var reader = new StreamReader(path, _strictUtf8, detectEncodingFromByteOrderMarks: false);
        var buffer = new char[4096];
        var line = new StringBuilder();
        var afterCr = false;
        int read;
        while ((read = await reader.ReadAsync(buffer, cancellationToken).ConfigureAwait(false)) > 0)
        {
            for (var index = 0; index < read; index++)
            {
                var ch = buffer[index];
                var skip = afterCr && ch == '\n';
                afterCr = ch == '\r';
                if (skip)
                {
                    continue;
                }

                line.Append(afterCr ? '\n' : ch);
                if (line.Length > maxLineChars)
                {
                    throw new ShellToolException($"A line in '{path}' exceeds the {maxLineChars}-character limit.");
                }

                if (afterCr || ch == '\n')
                {
                    yield return line.ToString();
                    line.Clear();
                }
            }
        }

        if (line.Length > 0)
        {
            yield return line.ToString();
        }
    }

    /// <summary>Writes a file as UTF-8 without a byte order mark.</summary>
    public static Task WriteAsync(string path, string content, CancellationToken cancellationToken)
        => File.WriteAllTextAsync(path, content, new UTF8Encoding(false), cancellationToken);

    /// <summary>Splits text at each LF and keeps the line breaks. No other character ends a line, so line numbers equal grep and ripgrep numbers.</summary>
    public static List<string> Split(string text)
    {
        var lines = new List<string>();
        var start = 0;
        while (start < text.Length)
        {
            var newline = text.IndexOf('\n', start);
            var end = newline < 0 ? text.Length : newline + 1;
            lines.Add(text[start..end]);
            start = end;
        }

        return lines;
    }
}
