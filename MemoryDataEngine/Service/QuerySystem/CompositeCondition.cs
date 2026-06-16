using System.Collections.Generic;
using MemoryDataEngine.Models;

namespace MemoryDataEngine.Service.QuerySystem
{
    public abstract class CompositeCondition : ICondition
    {
        protected List<ICondition> _conditions = new List<ICondition> ();

        public void Add (ICondition condition)
        {
            _conditions.Add (condition);
        }

        public void Remove (ICondition condition)
        {
            _conditions.Remove (condition);
        }

        public abstract bool Evaluate(Row row);
    }
        

}