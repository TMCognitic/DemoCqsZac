using DemoCqsZac.Models.Entities;
using DemoCqsZac.Tools.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace DemoCqsZac.Models.Commands
{
    public class AddLogCommand : ICommandDefinition
    {
        public AddLogCommand(string content, LogLevel level)
        {
            Uid = Guid.NewGuid();
            Content = content;
            Level = level;
        }

        public Guid Uid { get; }
        public string Content { get; }
        public LogLevel Level { get; }
    }
}
