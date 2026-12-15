using System;
using System.Globalization;
using System.IO;
using System.Text;
using CsvHelper;
using Frends.Excel.CreateFromCsv.Definitions;

namespace Frends.Excel.CreateFromCsv.Helpers;

internal static class FileHandler
{
    internal static string Rename(string path)
    {
        var result = path;
        var parent = Path.GetDirectoryName(path);
        var orgName = Path.GetFileNameWithoutExtension(path);
        int counter = 1;

        while (File.Exists(result))
        {
            var newName = $"{orgName} ({counter}){Path.GetExtension(path)}";
            result = Path.Combine(parent ?? string.Empty, newName);
            counter++;
        }

        return result;
    }

    internal static CsvReader CreateCsvReader(SheetData sheetData, Options options)
    {
        // The header is read as a regular record so that it is written to the sheet like any other row.
        var csvOptions = new CsvReaderOptions
        {
            HasHeader = false,
            TrimWhitespace = options.TrimValues,
            SkipEmptyLines = options.SkipEmptyRows,
            SkipLines = options.SkipRowsFromTop,
            Mode = options.IgnoreQuotes ? CsvMode.NoEscape : CsvMode.Rfc4180,
            MalformedData = CsvMalformedDataHandling.Throw,
        };

        Stream stream = File.OpenRead(sheetData.SourcePath);
        try
        {
            stream = DecodeUnicodeBom(stream);
            if (sheetData.Delimiter.Length == 1 && sheetData.Delimiter[0] < 128)
            {
                csvOptions = csvOptions with { Separator = sheetData.Delimiter[0] };
                return CsvReader.Create(stream, csvOptions);
            }

            // CsvHelper separators are single ASCII characters, so longer ones are mapped by a wrapper stream.
            return CsvReader.Create(new CsvSeparatorStream(stream, sheetData.Delimiter), csvOptions);
        }
        catch
        {
            stream.Dispose();
            throw;
        }
    }

    internal static object ParseValue(string value, CultureInfo culture)
    {
        if (string.IsNullOrWhiteSpace(value)) return string.Empty;
        if (double.TryParse(value, NumberStyles.Any, culture, out double number)) return number;
        if (DateTime.TryParse(value, culture, DateTimeStyles.None, out DateTime date)) return date;

        return value;
    }

    private static Stream DecodeUnicodeBom(Stream stream)
    {
        var bom = new byte[4];
        var bytesRead = stream.Read(bom, 0, bom.Length);
        stream.Position = 0;

        var hasUtf16Bom = bytesRead >= 2 &&
            ((bom[0] == 0xFE && bom[1] == 0xFF) || (bom[0] == 0xFF && bom[1] == 0xFE));
        var hasUtf32Bom = bytesRead >= 4 &&
            ((bom[0] == 0x00 && bom[1] == 0x00 && bom[2] == 0xFE && bom[3] == 0xFF) ||
             (bom[0] == 0xFF && bom[1] == 0xFE && bom[2] == 0x00 && bom[3] == 0x00));

        return hasUtf16Bom || hasUtf32Bom
            ? new Utf8TranscodingStream(new StreamReader(stream, Encoding.UTF8, true))
            : stream;
    }

#pragma warning disable SA1201 // Keep the stream interface grouped ahead of its decoder state.
    private sealed class Utf8TranscodingStream : Stream
    {
        /// <summary>Gets whether this stream supports reading.</summary>
        /// <example>True</example>
        public override bool CanRead => true;

        /// <summary>Gets whether this stream supports seeking.</summary>
        /// <example>False</example>
        public override bool CanSeek => false;

        /// <summary>Gets whether this stream supports writing.</summary>
        /// <example>False</example>
        public override bool CanWrite => false;

        /// <summary>Gets the length of this stream.</summary>
        /// <example>Not supported</example>
        public override long Length => throw new NotSupportedException();

        /// <summary>Gets or sets the position in this stream.</summary>
        /// <example>Not supported</example>
        public override long Position
        {
            get => throw new NotSupportedException();
            set => throw new NotSupportedException();
        }

        /// <summary>Reads UTF-8 encoded bytes from the decoded input.</summary>
        /// <param name="buffer">The destination byte buffer.</param>
        /// <param name="offset">The offset in the destination buffer.</param>
        /// <param name="count">The maximum number of bytes to read.</param>
        /// <returns>The number of bytes read.</returns>
        /// <example>Read(buffer, 0, buffer.Length)</example>
        public override int Read(byte[] buffer, int offset, int count)
        {
            if (buffer == null) throw new ArgumentNullException(nameof(buffer));
            if (offset < 0 || count < 0 || offset > buffer.Length - count)
                throw new ArgumentOutOfRangeException();
            if (count == 0) return 0;

            while (byteOffset == byteCount && !endOfStream)
            {
                var charactersRead = reader.Read(characters, 0, characters.Length);
                var flush = charactersRead == 0;
                encoder.Convert(
                    characters,
                    0,
                    charactersRead,
                    bytes,
                    0,
                    bytes.Length,
                    flush,
                    out _,
                    out byteCount,
                    out var completed);
                byteOffset = 0;
                endOfStream = flush && completed;
            }

            var bytesToCopy = Math.Min(count, byteCount - byteOffset);
            Array.Copy(bytes, byteOffset, buffer, offset, bytesToCopy);
            byteOffset += bytesToCopy;
            return bytesToCopy;
        }

        /// <summary>Flushes the stream.</summary>
        /// <example>Not supported</example>
        public override void Flush() => throw new NotSupportedException();

        /// <summary>Changes the position in this stream.</summary>
        /// <param name="offset">The position offset.</param>
        /// <param name="origin">The origin of the offset.</param>
        /// <returns>Not supported.</returns>
        /// <example>Not supported</example>
        public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();

        /// <summary>Changes the length of this stream.</summary>
        /// <param name="value">The new length.</param>
        /// <example>Not supported</example>
        public override void SetLength(long value) => throw new NotSupportedException();

        /// <summary>Writes bytes to the stream.</summary>
        /// <param name="buffer">The source byte buffer.</param>
        /// <param name="offset">The offset in the source buffer.</param>
        /// <param name="count">The number of bytes to write.</param>
        /// <example>Not supported</example>
        public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();

        /// <summary>Releases the resources used by the stream.</summary>
        /// <param name="disposing">Whether managed resources should be disposed.</param>
        /// <example>Dispose the stream after reading.</example>
        protected override void Dispose(bool disposing)
        {
            if (disposing) reader.Dispose();
            base.Dispose(disposing);
        }

        /// <summary>Initializes a new instance of the <see cref="Utf8TranscodingStream"/> class.</summary>
        /// <param name="reader">The reader that detects and decodes the source encoding.</param>
        /// <example>Constructed when a UTF-16 or UTF-32 byte order mark is detected.</example>
        internal Utf8TranscodingStream(StreamReader reader)
        {
            this.reader = reader;
        }

        private readonly StreamReader reader;
        private readonly Encoder encoder = Encoding.UTF8.GetEncoder();
        private readonly char[] characters = new char[4096];
        private readonly byte[] bytes = new byte[16384];
        private int byteOffset;
        private int byteCount;
        private bool endOfStream;
    }
#pragma warning restore SA1201
}
