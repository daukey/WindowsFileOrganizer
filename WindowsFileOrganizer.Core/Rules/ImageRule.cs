using System;
using System.Collections.Generic;
using System.Text;
using WindowsFileOrganizer.Core.Abstract;


// image rule -> organizes image and graphic files into a specified folder
//
// 

namespace WindowsFileOrganizer.Core.Rules
{
    public class ImageRule : FileRule
    {
        private readonly List<string> _extensions = new List<string>
        {
            ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".webp", ".svg"
        };

        public ImageRule(string targetFolder = "Images", bool isActive = true)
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
            return $"Organizes image and graphic files into '{TargetFolder}'.";
        }
    }
}