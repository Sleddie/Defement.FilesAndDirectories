#if NETCOREAPP3_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
#nullable enable
#endif

using System;
using System.IO;
using System.Text;

namespace Defement.FilesAndDirectories
{
    /// <summary>Provides methods for reading from files.</summary>
    public static class FileExplore
    {
        /// <summary>Safely opens file and reads its content as text.</summary>
        /// <param name="sourceFilePath">The text file location full path.</param>
        /// <param name="encoding">The encoding used to read the file. Uses the system's default encoding when <c>null</c>.</param>
        /// <returns>The text from the file.</returns>
#if NETCOREAPP3_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
        public static string OpenAndReadText(string? sourceFilePath, Encoding? encoding = null)
#else
        public static string OpenAndReadText(string sourceFilePath, Encoding encoding = null)
#endif
        {
            if (string.IsNullOrWhiteSpace(sourceFilePath)
                || !File.Exists(sourceFilePath))
            {
                return "";
            }

            string text;

            try
            {
                text = encoding is null
                    ? File.ReadAllText(sourceFilePath)
                    : File.ReadAllText(sourceFilePath, encoding);
            }
            catch
            {
                string fileName = Path.GetFileName(sourceFilePath);
                string openPath = Path.Combine(
#if NETCOREAPP || NETSTANDARD1_3_OR_GREATER || NET46_OR_GREATER
                    AppContext.BaseDirectory,
#else
                    AppDomain.CurrentDomain.BaseDirectory,
#endif
                    fileName);

                try
                {
                    File.Copy(sourceFilePath, openPath, true);
                    text = encoding is null
                        ? File.ReadAllText(openPath)
                        : File.ReadAllText(openPath, encoding);
                }
                catch
                {
                    return "";
                }

                try
                {
                    File.Delete(openPath);
                }
                finally { }
            }

            return text;
        }

        /// <summary>Safely opens file and reads its content as text.</summary>
        /// <param name="sourceFile">The text file information instance.</param>
        /// <param name="encoding">The encoding used to read the file. Uses the system's default encoding when <c>null</c>.</param>
        /// <returns>The text from the file.</returns>
#if NETCOREAPP3_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
        public static string OpenAndReadText(this FileInfo? sourceFile, Encoding? encoding = null)
#else
        public static string OpenAndReadText(this FileInfo sourceFile, Encoding encoding = null)
#endif
        {
            if (sourceFile is null)
            {
                return "";
            }

            return OpenAndReadText(sourceFile.FullName, encoding);
        }
    }
}