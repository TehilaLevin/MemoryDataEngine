using MemoryDataEngine.Models;

namespace MemoryDataEngine.Service.QuerySystem
{
    public interface ICondition
    {
        bool Evaluate(Row row);
    }
}



