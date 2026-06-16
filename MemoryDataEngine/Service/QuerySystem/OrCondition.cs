using MemoryDataEngine.Models;

namespace MemoryDataEngine.Service.QuerySystem
{
    public class OrCondition: CompositeCondition
    {
        public OrCondition() { }    

        public override bool Evaluate(Row row)
        {
            if (_conditions.Count == 0)
                return false;
            foreach (var condition in _conditions)
            {
                if (condition.Evaluate(row)== true)
                    return true;
            }
            return false;
        }
    }
}
