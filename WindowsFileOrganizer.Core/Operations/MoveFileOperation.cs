using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using WindowsFileOrganizer.Core.Interfaces;

/*
 *main operation file 
 *gets the source path and target folder name from the rule and moves the file to the target folder
 *collision handling is done by appending a number to the file name if a file with the same name already exists in the target folder
 *
 *added undo functionality to move the file back to its original location if needed -2
 *
 */

namespace WindowsFileOrganizer.Core.Operations
{
    public class MoveFileOperation : IFileOperation
    {
        private string _actualDestinationPath = string.Empty;
        private bool _createdTargetDirectory = false;
        public string FileName { get; }
        public string Extension { get; }
        public string SourcePath { get; }
        public string DestinationFolder { get; }
        public string Status { get; private set; }
        public bool CanExecute { get; private set; }
        public bool IsExecuted { get; private set; }
        public string LastError { get; private set; } = string.Empty;

        public MoveFileOperation(string sourcePath, string targetFolderName = "")
        {
            if (string.IsNullOrWhiteSpace(sourcePath))
            {
                throw new ArgumentException("Source file path cannot be empty.");
            }

            SourcePath = sourcePath;
            FileName = Path.GetFileName(sourcePath);

            string rawExtension = Path.GetExtension(sourcePath);
            Extension = string.IsNullOrWhiteSpace(rawExtension)
                ? "(none)"
                : rawExtension.ToLowerInvariant();

            if (string.IsNullOrWhiteSpace(targetFolderName))
            {
                DestinationFolder = "Stays here";
                Status = "No Rule";
                CanExecute = false;
            }
            else
            {
                DestinationFolder = targetFolderName.Trim();
                Status = "Ready";
                CanExecute = true;
            }

            IsExecuted = false;
        }

        public bool Execute()
        {
            if (!CanExecute || IsExecuted)
            {
                return false;
            }

            try
            {
                if (!File.Exists(SourcePath))
                {
                    LastError = "Source file no longer exists.";
                    Status = "Failed";
                    CanExecute = false;
                    return false;
                }

                string sourceDirectory = Path.GetDirectoryName(SourcePath) ?? string.Empty;

                string targetDirectory = Path.Combine(sourceDirectory, DestinationFolder);

                if (!Directory.Exists(targetDirectory))
                {
                    Directory.CreateDirectory(targetDirectory);
                    _createdTargetDirectory = true;
                }

                string targetPath = GetUniqueFilePath(targetDirectory, FileName);
                File.Move(SourcePath, targetPath);

                _actualDestinationPath = targetPath;
                IsExecuted = true;
                CanExecute = false;
                Status = "Moved";
                LastError = string.Empty;

                return true;
            }
            catch (Exception ex)
            {
                LastError = ex.Message;
                Status = "Failed";
                return false;
            }
        }

        public bool Undo()
        {
            if (!IsExecuted || string.IsNullOrWhiteSpace(_actualDestinationPath))
            {
                return false;
            }

            try
            {
                if (!File.Exists(_actualDestinationPath))
                {
                    LastError = "Moved file could not be found to restore.";
                    Status = "Failed";
                    return false;
                }

                string sourceDirectory = Path.GetDirectoryName(SourcePath) ?? string.Empty;
                string restorePath = File.Exists(SourcePath)
                    ? GetUniqueFilePath(sourceDirectory, FileName)
                    : SourcePath;

                string targetDirectory = Path.GetDirectoryName(_actualDestinationPath) ?? string.Empty;

                File.Move(_actualDestinationPath, restorePath);

                // if newly created target directory is empty after moving the file back, delete it
                if (_createdTargetDirectory &&
                    Directory.Exists(targetDirectory) &&
                    Directory.GetFileSystemEntries(targetDirectory).Length == 0)
                {
                    Directory.Delete(targetDirectory);
                }

                _actualDestinationPath = string.Empty;
                _createdTargetDirectory = false;
                IsExecuted = false;
                CanExecute = true;
                Status = "Restored";
                LastError = string.Empty;

                return true;
            }
            catch (Exception ex)
            {
                LastError = ex.Message;
                Status = "Failed";
                return false;
            }
        }

        private static string GetUniqueFilePath(string directory, string fileName)
        {
            string candidate = Path.Combine(directory, fileName);

            if (!File.Exists(candidate))
            {
                return candidate;
            }

            string nameWithoutExt = Path.GetFileNameWithoutExtension(fileName);
            string ext = Path.GetExtension(fileName);
            int counter = 1;

            while (File.Exists(candidate))
            {
                candidate = Path.Combine(directory, $"{nameWithoutExt}_{counter}{ext}");
                counter++;
            }
            return candidate;
        }
    }
}
