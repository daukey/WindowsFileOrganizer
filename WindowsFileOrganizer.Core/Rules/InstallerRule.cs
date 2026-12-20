using System;
using System.Collections.Generic;
using System.Text;
using WindowsFileOrganizer.Core.Abstract;

namespace WindowsFileOrganizer.Core.Rules
{
    public class InstallerRule : FileRule
    {
        private readonly List<string> _extensions = new List<string>
        {
            ".exe", ".msi", ".msix", ".appx", ".msp"
        };

        public InstallerRule(string targetFolder = "Installers", bool isActive = true)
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
            return $"Organizes Windows installers and setup files into '{TargetFolder}'.";
        }
    }
}