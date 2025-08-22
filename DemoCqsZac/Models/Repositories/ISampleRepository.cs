using DemoCqsZac.Models.Commands;
using DemoCqsZac.Models.Entities;
using DemoCqsZac.Models.Queries;
using DemoCqsZac.Tools.Commands;
using DemoCqsZac.Tools.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoCqsZac.Models.Repositories
{
    public interface ISampleRepository : 
        IQueryHandler<GetDateQuery, DateTime>,
        IQueryHandler<GetLogData, IEnumerable<LogData>>,
        ICommandHandler<AddLogCommand>
    {
    }
}
