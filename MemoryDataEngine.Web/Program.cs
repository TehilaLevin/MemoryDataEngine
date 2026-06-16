using MemoryDataEngine.Models;
using MemoryDataEngine.Service;
using MemoryDataEngine.Service.QuerySystem;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

var database = new Database { Name = "MainDatabase" };
var client = new DatabaseClient(database);

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapPost("/api/table/create", (TableRequest request) =>
{
    try
    {
        var schema = new Schema();
        var columnDefs = request.Columns.Split(',');

        foreach (var colDef in columnDefs)
        {
            var parts = colDef.Trim().Split(':');
            if (parts.Length == 2)
            {
                var colName = parts[0].Trim();
                var colType = parts[1].Trim();

                DataType dataType = colType.ToLower() switch
                {
                    "int" => DataType.Int,
                    "string" => DataType.String,
                    "bool" => DataType.Bool,
                    _ => DataType.String
                };

                schema.Columns.Add(new Column(colName, dataType));
            }
        }

        client.CreateTable(request.TableName, schema);
        return Results.Ok(new { message = $"Table '{request.TableName}' created with {schema.Columns.Count} columns" });
    }
    catch (Exception ex)
    {
        return Results.BadRequest(new { message = ex.Message });
    }
});

app.MapPost("/api/table/remove", (TableRequest request) =>
{
    try
    {
        client.RemoveTable(request.TableName);
        return Results.Ok(new { message = $"Table '{request.TableName}' removed successfully" });
    }
    catch (Exception ex)
    {
        return Results.BadRequest(new { message = ex.Message });
    }
});

app.MapPost("/api/row/insert", (RowRequest request) =>
{
    try
    {
        var row = new Row();
        var dataPairs = request.RowData.Split(',');

        foreach (var pair in dataPairs)
        {
            var parts = pair.Trim().Split(':');
            if (parts.Length == 2)
            {
                var key = parts[0].Trim();
                var value = parts[1].Trim();

                if (int.TryParse(value, out int intVal))
                    row.Values[key] = intVal;
                else if (bool.TryParse(value, out bool boolVal))
                    row.Values[key] = boolVal;
                else
                    row.Values[key] = value;
            }
        }

        client.InsertRow(request.TableName, row);
        return Results.Ok(new { message = $"Row inserted into '{request.TableName}' with {row.Values.Count} values" });
    }
    catch (Exception ex)
    {
        return Results.BadRequest(new { message = ex.Message });
    }
});

app.MapPost("/api/row/query", (QueryRequest request) =>
{
    try
    {
        object queryValue;
        if (int.TryParse(request.Value, out int intVal))
            queryValue = intVal;
        else if (bool.TryParse(request.Value, out bool boolVal))
            queryValue = boolVal;
        else
            queryValue = request.Value;

        var condition = new SimpleCondition(request.ColumnName, queryValue, "=");
        var result = client.QueryRows(request.TableName, condition);

        var data = result.Rows.Select(r => r.Values).ToList();
        return Results.Ok(new { message = $"Found {data.Count} row(s)", data });
    }
    catch (Exception ex)
    {
        return Results.BadRequest(new { message = ex.Message });
    }
});

app.MapPost("/api/row/delete", (QueryRequest request) =>
{
    try
    {
        object queryValue;
        if (int.TryParse(request.Value, out int intVal))
            queryValue = intVal;
        else if (bool.TryParse(request.Value, out bool boolVal))
            queryValue = boolVal;
        else
            queryValue = request.Value;

        var condition = new SimpleCondition(request.ColumnName, queryValue, "=");
        client.DeleteRows(request.TableName, condition);

        return Results.Ok(new { message = $"Rows deleted from '{request.TableName}'" });
    }
    catch (Exception ex)
    {
        return Results.BadRequest(new { message = ex.Message });
    }
});

app.MapPost("/api/table/list", () =>
{
    try
    {
        var tables = new List<object>();
        var dbType = database.GetType();
        var tablesField = dbType.GetField("tables", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        
        if (tablesField != null)
        {
            var tablesDict = tablesField.GetValue(database) as Dictionary<string, Table>;
            if (tablesDict != null)
            {
                foreach (var kvp in tablesDict)
                {
                    var table = kvp.Value;
                    tables.Add(new
                    {
                        name = table.Name,
                        columns = table.Schema.Columns.Select(c => new { name = c.Name, type = c.Type.ToString() }).ToList(),
                        rowCount = table.Rows.Count
                    });
                }
            }
        }
        
        return Results.Ok(new { tables });
    }
    catch (Exception ex)
    {
        return Results.BadRequest(new { message = ex.Message });
    }
});

app.MapPost("/api/table/copy", (CopyTableRequest request) =>
{
    try
    {
        var sourceTable = database.GetTable(request.SourceTableName);
        if (sourceTable == null)
        {
            return Results.BadRequest(new { message = $"Table '{request.SourceTableName}' not found" });
        }

        var copiedTable = sourceTable.deepCopy();
        copiedTable.Name = request.NewTableName;
        database.AddTable(copiedTable);

        return Results.Ok(new { message = $"Table '{request.SourceTableName}' copied to '{request.NewTableName}' with {copiedTable.Rows.Count} rows" });
    }
    catch (Exception ex)
    {
        return Results.BadRequest(new { message = ex.Message });
    }
});

app.MapPost("/api/table/data", (TableDataRequest request) =>
{
    try
    {
        var table = database.GetTable(request.TableName);
        if (table == null)
        {
            return Results.BadRequest(new { message = $"Table '{request.TableName}' not found" });
        }

        var data = table.Rows.Select(r => r.Values).ToList();
        return Results.Ok(new { data });
    }
    catch (Exception ex)
    {
        return Results.BadRequest(new { message = ex.Message });
    }
});

app.MapPost("/api/row/update", (UpdateRequest request) =>
{
    try
    {
        object queryValue;
        if (int.TryParse(request.Value, out int intVal))
            queryValue = intVal;
        else if (bool.TryParse(request.Value, out bool boolVal))
            queryValue = boolVal;
        else
            queryValue = request.Value;

        var newValues = new Dictionary<string, object>();
        var updatePairs = request.UpdateData.Split(',');

        foreach (var pair in updatePairs)
        {
            var parts = pair.Trim().Split(':');
            if (parts.Length == 2)
            {
                var key = parts[0].Trim();
                var val = parts[1].Trim();

                if (int.TryParse(val, out int intV))
                    newValues[key] = intV;
                else if (bool.TryParse(val, out bool boolV))
                    newValues[key] = boolV;
                else
                    newValues[key] = val;
            }
        }

        var condition = new SimpleCondition(request.ColumnName, queryValue, "=");
        client.UpdateRows(request.TableName, condition, newValues);

        return Results.Ok(new { message = $"Rows updated in '{request.TableName}' with {newValues.Count} new value(s)" });
    }
    catch (Exception ex)
    {
        return Results.BadRequest(new { message = ex.Message });
    }
});

app.Run();

record TableRequest(string TableName, string Columns);
record RowRequest(string TableName, string RowData);
record QueryRequest(string TableName, string ColumnName, string Value);
record UpdateRequest(string TableName, string ColumnName, string Value, string UpdateData);
record CopyTableRequest(string SourceTableName, string NewTableName);
record TableDataRequest(string TableName);
