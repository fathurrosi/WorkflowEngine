using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace WorkflowEngine.Workflow.Infrastructure.Extensions
{

    public static class StringExtensions
    {
        /// <summary>
        /// Converts a string to PascalCase.
        /// Examples:
        /// "hello world"       -> "HelloWorld"
        /// "hello_world"       -> "HelloWorld"
        /// "hello-world"       -> "HelloWorld"
        /// "PDF annotation"    -> "PdfAnnotation"
        /// </summary>
        public static string ToPascalCase(this string? input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return string.Empty;

            var words = Regex
                .Split(input.Trim(), @"[^a-zA-Z0-9]+")
                .Where(x => !string.IsNullOrWhiteSpace(x));

            return string.Concat(
                words.Select(word =>
                    char.ToUpperInvariant(word[0]) +
                    word[1..].ToLowerInvariant()));
        }

        /// <summary>
        /// Converts a string to camelCase.
        /// Examples:
        /// "hello world"       -> "helloWorld"
        /// "hello_world"       -> "helloWorld"
        /// "hello-world"       -> "helloWorld"
        /// "PDF annotation"    -> "pdfAnnotation"
        /// </summary>
        public static string ToCamelCase(this string? input)
        {
            var pascalCase = input.ToPascalCase();

            if (string.IsNullOrEmpty(pascalCase))
                return string.Empty;

            return char.ToLowerInvariant(pascalCase[0]) +
                   pascalCase[1..];
        }

        public static string ToReadable(this string input)
        {
            return Regex.Replace(input, "(\\B[A-Z])", " $1");
        }
        public static bool Compare(this string source, string value)
        {
            return $"{source}".ToLower() == $"{value}".ToLower();
        }
    }
}
