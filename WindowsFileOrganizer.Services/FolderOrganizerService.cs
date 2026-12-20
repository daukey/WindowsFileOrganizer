using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using WindowsFileOrganizer.Core.Abstract;
using WindowsFileOrganizer.Core.Interfaces;
using WindowsFileOrganizer.Core.Operations;
using WindowsFileOrganizer.Core.Rules;

namespace WindowsFileOrganizer.Services
{
    public class FolderOrganizerService
    {
        private readonly List<List<IFileOperation>> _undoHistory = new List<List<IFileOperation>>();

        public List<FileRule> Rules { get; }
        public List<IFileOperation> CurrentOperations { get; }
        public List<HistoryEntry> History { get; }

        public string CurrentFolderPath { get; private set; } = string.Empty;
        public bool CanUndo => _undoHistory.Count > 0;

        public int ReadyCount
        {
            get
            {
                int count = 0 ;
                foreach (IFileOperation operation in CurrentOperations)
                {
                    if (operation.CanExecute)
                    {
                        count++;
                    }
                }
                return count;
            }
        }

        public FolderOrganizerService()
        {
            Rules = DefaultRuleFactory.CreateDefaultRules();
            CurrentOperations = new List<IFileOperation>();
            History = new List<HistoryEntry>();
        }

        public List<IFileOperation> ScanFolder(string folderPath)
        {
            if (string.IsNullOrWhiteSpace(folderPath) || !Directory.Exists(folderPath))
            {
                throw new DirectoryNotFoundException("Selected folder does not exist.");
            }

            CurrentFolderPath = folderPath;
            CurrentOperations.Clear();

            string[] files = Directory.GetFiles(folderPath);

            foreach (string filePath in files)
            {
                string extension = Path.GetExtension(filePath);
                FileRule? matchedRule = FindMatchingRule(extension);

                string targetFolder = matchedRule != null
                    ? matchedRule.TargetFolder
                    : string.Empty;

                IFileOperation operation = new MoveFileOperation(filePath, targetFolder);
                CurrentOperations.Add(operation);
            }

            return CurrentOperations;
        }

        public void AddRule(FileRule rule)
        {
            if (rule == null)
            {
                throw new ArgumentNullException(nameof(rule));
            }

            Rules.Add(rule);
        }
        public bool RemoveRule(FileRule rule)
        {
            if (rule is not CustomRule)
            {
                return false;
            }

            return Rules.Remove(rule);
        }

        public int ExecuteAll(out int failedCount)
        {
            List<IFileOperation> executedBatch = new List<IFileOperation>();
            int movedCount = 0;
            failedCount = 0;

            foreach (IFileOperation operation in CurrentOperations)
            {
                if (!operation.CanExecute)
                {
                    continue;
                }

                if (operation.Execute())
                {
                    movedCount++;
                    executedBatch.Add(operation);
                }
                else
                {
                    failedCount++;
                }
            }

            if (executedBatch.Count > 0)
            {
                _undoHistory.Add(executedBatch);
            }

            if (movedCount > 0 || failedCount > 0)
            {
                string folderName = Path.GetFileName(CurrentFolderPath);
                if (string.IsNullOrWhiteSpace(folderName))
                {
                    folderName = CurrentFolderPath;
                }

                string resultText = failedCount == 0
                    ? "Success"
                    : $"{failedCount} failed";

                History.Insert(0, new HistoryEntry(
                    "Move",
                    $"{movedCount} file(s) moved in '{folderName}'",
                    resultText));
            }

            return movedCount;
        }

        public int UndoLast(out int failedCount)
        {
            failedCount = 0;

            if (_undoHistory.Count == 0)
            {
                return 0;
            }

            int lastIndex = _undoHistory.Count - 1;
            List<IFileOperation> lastBatch = _undoHistory[lastIndex];
            _undoHistory.RemoveAt(lastIndex);

            int restoredCount = 0;

            for (int i = lastBatch.Count - 1; i >= 0; i--)
            {
                if (lastBatch[i].Undo())
                {
                    restoredCount++;
                }
                else
                {
                    failedCount++;
                }
            }

            string resultText = failedCount == 0
                ? "Restored"
                : $"{failedCount} failed";

            History.Insert(0, new HistoryEntry(
                "Undo",
                $"{restoredCount} file(s) restored to original location",
                resultText));

            return restoredCount;
        }

        public void ClearHistory()
        {
            History.Clear();
        }

        private FileRule? FindMatchingRule(string extension)
        {
            foreach (FileRule rule in Rules)
            {
                if (rule.IsActive && rule.IsMatch(extension))
                {
                    return rule;
                }
            }

            return null;
        }
    }

    public class HistoryEntry
    {
        public string Time { get; }
        public string Action { get; }
        public string Details { get; }
        public string Result { get; }

        public HistoryEntry(string action, string details, string result)
        {
            Time = DateTime.Now.ToString("HH:mm:ss");
            Action = action;
            Details = details;
            Result = result;
        }
    }
}