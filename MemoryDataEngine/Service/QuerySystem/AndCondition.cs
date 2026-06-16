using MemoryDataEngine.Models;

namespace MemoryDataEngine.Service.QuerySystem
{
    public class AndCondition : CompositeCondition
    {
        public AndCondition() { }

        public override bool Evaluate(Row row)
        {
            if (_conditions.Count == 0)
                return true;
                
            foreach (var condition in _conditions)
            {
                if (condition.Evaluate(row) == false)
                    return false;
            }
            return true;
        }
    }

}