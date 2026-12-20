using System;
using System.Collections.Generic;
using System.Text;

// interface segment 
//
// did not use set in order to keep this interface read only -u 

namespace WindowsFileOrganizer.Core.Interfaces
{
    public interface IFileOperation
    {
        string FileName { get; }
        string Extension { get; }
        string SourcePath { get; }
        string DestinationFolder { get; }
        string Status { get; }

        bool CanExecute { get; }
        bool IsExecuted { get; }

        bool Execute();
        bool Undo();
    }
}
