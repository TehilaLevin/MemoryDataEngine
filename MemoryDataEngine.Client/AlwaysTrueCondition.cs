using MemoryDataEngine.Models;
using MemoryDataEngine.Service.QuerySystem;

namespace MemoryDataEngine.Client
{
    public class AlwaysTrueCondition : ICondition
    {
        public bool Evaluate(Row row)
        {
            return true;
        }
    }
}
