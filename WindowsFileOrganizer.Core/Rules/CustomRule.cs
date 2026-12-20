using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using WindowsFileOrganizer.Core.Abstract;

// for anything besides the default rules. 
// made for making custom rules for any file extension.
// doesnt work on folders for now, only files.

namespace WindowsFileOrganizer.Core.Rules
{
    public class CustomRule : FileRule
    {
        private readonly List<string> _extensions = new List<string>();

        public CustomRule(string targetFolder, List<string> extensions, bool isActive = true)
            : base(targetFolder, isActive)
        {
            if (extensions == null)
            {
                throw new ArgumentException("Please enter at least one file extension.");
            }

            foreach (string ext in extensions)
            {
                string normalized = NormalizeExtension(ext);

                if (string.IsNullOrWhiteSpace(normalized) || normalized == ".")
                {
                    continue;
                }

                if (normalized.Contains(" ") || normalized.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
                {
                    throw new ArgumentException($"Invalid file extension: '{ext.Trim()}'.");
                }

                if (!_extensions.Contains(normalized))
                {
                    _extensions.Add(normalized);
                }
            }

            if (_extensions.Count == 0)
            {
                throw new ArgumentException("Please enter at least one valid file extension (e.g. .mp3, .wav).");
            }
        }

        public CustomRule(string targetFolder, string commaSeparatedExtensions, bool isActive = true)
            : this(targetFolder, ParseExtensions(commaSeparatedExtensions), isActive)
        {
        }

        public override string ExtensionsDisplay => string.Join(", ", _extensions);

        public override bool IsMatch(string extension)
        {
            return _extensions.Contains(NormalizeExtension(extension));
        }

        public override string GetDescription()
        {
            return $"Custom rule: moves {_extensions.Count} file type(s) into '{TargetFolder}'.";
        }

        private static List<string> ParseExtensions(string input)
        {
            List<string> result = new List<string>();

            if (string.IsNullOrWhiteSpace(input))
            {
                return result;
            }

            string[] parts = input.Split(',');
            foreach (string part in parts)
            {
                if (!string.IsNullOrWhiteSpace(part))
                {
                    result.Add(part.Trim());
                }
            }

            return result;
        }
    }
}