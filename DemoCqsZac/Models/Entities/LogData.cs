using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoCqsZac.Models.Entities
{
    public class LogData
    {
        public LogData(Guid uid, string content, LogLevel level)
        {
            Uid = uid;
            Content = content;
            Level = level;
        }

        public Guid Uid { get; }
        public string Content { get; }
        public LogLevel Level { get; }
    }
}
