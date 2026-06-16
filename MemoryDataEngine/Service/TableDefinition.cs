
using MemoryDataEngine.Models;

namespace MemoryDataEngine.Service
{ 

    public class TableDefinition
    {

    private string _tableName;
    private List<Column> _columns = new List<Column>();

    public TableDefinition() { }


    public TableDefinition(string name)
    {
        _tableName = name;
    }

        public TableDefinition createTable(string name)
    {
        _tableName = name;
        return this;
    }

    public TableDefinition AddColumn(string columnName, DataType dataType)
    {
        _columns.Add(new Column(columnName, dataType));
        return this;
    }

        public Table Build()
    {
        Schema schema = new Schema { Columns = _columns };

        return new Table(_tableName, schema);
    }

    }

}




