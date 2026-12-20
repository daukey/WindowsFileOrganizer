using System;
using System.Collections.Generic;
using System.Text;
using WindowsFileOrganizer.Core.Abstract;

// rule for archived files -> organizes archive files into a specified folder

namespace WindowsFileOrganizer.Core.Rules
{
    public class ArchiveRule : FileRule
    {
        private readonly List<string> _extensions = new List<string>
        {
            ".zip", ".rar", ".7z", ".tar", ".gz"
        };

        public ArchiveRule(string targetFolder = "Archives", bool isActive = true)
            : base(targetFolder, isActive)
        {
        }

        public override string ExtensionsDisplay => string.Join(", ", _extensions);

        public override bool IsMatch(string extension)
        {
            return _extensions.Contains(NormalizeExtension(extension));
        }
    }
}
