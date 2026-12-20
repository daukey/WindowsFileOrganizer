using System;
using System.Collections.Generic;
using System.Text;
using WindowsFileOrganizer.Core.Abstract;

namespace WindowsFileOrganizer.Core.Rules
{
    public class VideoRule : FileRule
    {
        private readonly List<string> _extensions = new List<string>
        {
            ".mp4", ".mkv", ".avi", ".mov", ".wmv", ".webm", ".flv"
        };

        public VideoRule(string targetFolder = "Videos", bool isActive = true)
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
            return $"Organizes video files into '{TargetFolder}'.";
        }
    }
}