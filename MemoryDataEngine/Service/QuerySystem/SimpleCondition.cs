using MemoryDataEngine.Models;
using System.Linq;
using System;

namespace MemoryDataEngine.Service.QuerySystem
{
    public class SimpleCondition : ICondition
    {
        private int _columnName;
        private object _targetValue;
        private string _currentOperator;

        public SimpleCondition (int columnName, object targetValue, string currentOperator)
        {
            _columnName = columnName;
            _targetValue = targetValue;
            _currentOperator = currentOperator;
        }

        public bool Evaluate(Row row)
        {
            if (row == null || row.Values == null)
                return false;

            if (!row.Values.ContainsKey(_columnName))
                return false;

            var rowValue = row.Values[_columnName];

            if (rowValue == null)
                return false;

            if (_currentOperator == "=")
            {
                return rowValue.Equals(_targetValue);
            }
            return false;
        }

    }

}

