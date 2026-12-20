using System;
using System.Collections.Generic;
using System.Text;
using WindowsFileOrganizer.Core.Abstract;

// document rule -> organizes document files into a specified folder
//

namespace WindowsFileOrganizer.Core.Rules
{
    public class DocumentRule : FileRule
    {
        private readonly List<string> _extensions = new List<string>
        {
            ".pdf", ".doc", ".docx", ".txt", ".xls", ".xlsx", ".ppt", ".pptx", ".csv"
        };

        public DocumentRule(string targetFolder = "Documents", bool isActive = true)
            : base(targetFolder, isActive)
        {
        }

        public override string ExtensionsDisplay => string.Join(", ", _extensions);

        public override bool IsMatch(string extension)
        {
            return _extensions.Contains(NormalizeExtension(extension));
        }

        public override string GetDescription()
        {
            return $"Organizes office and text documents into '{TargetFolder}'.";
        }
    }
}
