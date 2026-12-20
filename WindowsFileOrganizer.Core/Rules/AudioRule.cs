using System;
using System.Collections.Generic;
using System.Text;
using WindowsFileOrganizer.Core.Abstract;

namespace WindowsFileOrganizer.Core.Rules
{
    public class AudioRule : FileRule
    {
        private readonly List<string> _extensions = new List<string>
        {
            ".mp3", ".wav", ".flac", ".aac", ".ogg", ".m4a", ".wma"
        };

        public AudioRule(string targetFolder = "Audios", bool isActive = true)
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
            return $"Organizes audio and music files into '{TargetFolder}'.";
        }
    }
}