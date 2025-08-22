using DemoCqsZac.Models.Commands;
using DemoCqsZac.Models.Entities;
using DemoCqsZac.Models.Queries;
using DemoCqsZac.Models.Repositories;

namespace DemoCqsZac.Models.Services
{
    public class SampleService : ISampleRepository
    {
        private IList<LogData> _items;

        public SampleService(IList<LogData> items)
        {
            _items = items;
        }

        public DateTime Execute(GetDateQuery query)
        {
            return DateTime.Now;
        }

        public bool Execute(AddLogCommand command)
        {
            try
            {
                _items.Add(new LogData(command.Uid, command.Content, command.Level));
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public IEnumerable<LogData> Execute(GetLogData query)
        {
            return _items;
        }
    }
}
