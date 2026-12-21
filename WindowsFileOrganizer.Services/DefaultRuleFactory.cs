using System;
using System.Collections.Generic;
using System.Text;
using WindowsFileOrganizer.Core.Abstract;
using WindowsFileOrganizer.Core.Rules;

/*
 * sets up default rules for organizing files into folders based on their extensions
 */


namespace WindowsFileOrganizer.Services
{
    public static class DefaultRuleFactory
    {
        public static List<FileRule> CreateDefaultRules()
        {
            return new List<FileRule>
            {                 
                new ArchiveRule(),
                new AudioRule(),
                new DocumentRule(),
                new ImageRule(),
                new InstallerRule(),
                new VideoRule()
            };
        }
    }
}