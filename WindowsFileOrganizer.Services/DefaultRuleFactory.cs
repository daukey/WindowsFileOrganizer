using System;
using System.Collections.Generic;
using System.Text;
using WindowsFileOrganizer.Core.Abstract;
using WindowsFileOrganizer.Core.Rules;

/*
 * 
 * 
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