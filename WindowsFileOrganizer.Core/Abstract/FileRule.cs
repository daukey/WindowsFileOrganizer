using System;
using System.Collections.Generic;
using System.Text;
using System.IO;

// rules to determine how to organize files into folders 
// 

namespace WindowsFileOrganizer.Core.Abstract
{
    public abstract class FileRule
    {
        private string _targetFolder = string.Empty;

        public string TargetFolder
        {
            get => _targetFolder;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Target folder name cannot be empty.");
                }

                string cleaned = value.Trim();

                if (cleaned.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
                {
                    throw new ArgumentException("Target folder name contains invalid Windows characters.");
                }

                _targetFolder = cleaned;
            }
        }

        public bool IsActive { get; set; }

        public abstract string ExtensionsDisplay { get; }


        protected FileRule(string targetFolder, bool isActive = true)
        {
            TargetFolder = targetFolder;
            IsActive = isActive;
        }


        public abstract bool IsMatch(string extension);

        public virtual string GetDescription()
        {
            return $"Moves matching files to the '{TargetFolder}' folder.";
        }

        protected static string NormalizeExtension(string extension)
        {
            if (string.IsNullOrWhiteSpace(extension))
            {
                return string.Empty;
            }

            string cleaned = extension.Trim().ToLowerInvariant();
            return cleaned.StartsWith(".") ? cleaned : "." + cleaned;
        }
    }
}