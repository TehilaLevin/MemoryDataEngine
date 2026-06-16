using System.Windows;
using System.Windows.Controls;
using MemoryDataEngine.Models;
using MemoryDataEngine.Service;
using MemoryDataEngine.Service.QuerySystem;
using System.Data;

namespace MemoryDataEngine.Client
{
    public partial class MainWindow : Window
    {
        private Database database;
        private DatabaseClient client;

        public MainWindow()
        {
            InitializeComponent();
            database = new Database { Name = "MainDatabase" };
            client = new DatabaseClient(database);
            UpdateStatus("✅ Database initialized successfully!");
        }

        private void CreateTable_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var tableName = txtTableName.Text.Trim();
                if (string.IsNullOrEmpty(tableName))
                {
                    UpdateStatus("❌ Please enter a table name");
                    return;
                }

                var schema = new Schema();
                var columnDefs = txtColumns.Text.Split(',');
                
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

                var result = client.CreateTable(tableName, schema);
                UpdateStatus($"✅ Table '{tableName}' created with {schema.Columns.Count} columns");
                ClearResults();
            }
            catch (Exception ex)
            {
                UpdateStatus($"❌ Error: {ex.Message}");
            }
        }

        private void RemoveTable_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var tableName = txtTableName.Text.Trim();
                if (string.IsNullOrEmpty(tableName))
                {
                    UpdateStatus("❌ Please enter a table name");
                    return;
                }

                var result = client.RemoveTable(tableName);
                UpdateStatus($"✅ Table '{tableName}' removed successfully");
                ClearResults();
            }
            catch (Exception ex)
            {
                UpdateStatus($"❌ Error: {ex.Message}");
            }
        }

        private void InsertRow_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var tableName = txtTableName.Text.Trim();
                if (string.IsNullOrEmpty(tableName))
                {
                    UpdateStatus("❌ Please enter a table name");
                    return;
                }

                var row = new Row();
                var dataPairs = txtRowData.Text.Split(',');
                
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

                var result = client.InsertRow(tableName, row);
                UpdateStatus($"✅ Row inserted into '{tableName}' with {row.Values.Count} values");
            }
            catch (Exception ex)
            {
                UpdateStatus($"❌ Error: {ex.Message}");
            }
        }

        private void QueryRows_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var tableName = txtTableName.Text.Trim();
                if (string.IsNullOrEmpty(tableName))
                {
                    UpdateStatus("❌ Please enter a table name");
                    return;
                }

                var columnName = txtQueryColumn.Text.Trim();
                var value = txtQueryValue.Text.Trim();
                
                object queryValue;
                if (int.TryParse(value, out int intVal))
                    queryValue = intVal;
                else if (bool.TryParse(value, out bool boolVal))
                    queryValue = boolVal;
                else
                    queryValue = value;

                var condition = new SimpleCondition(columnName, queryValue, "=");
                var result = client.QueryRows(tableName, condition);
                
                DisplayResults(result.Rows);
                UpdateStatus($"✅ Query executed: Found {result.Rows.Count} row(s)");
            }
            catch (Exception ex)
            {
                UpdateStatus($"❌ Error: {ex.Message}");
            }
        }

        private void DeleteRows_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var tableName = txtTableName.Text.Trim();
                if (string.IsNullOrEmpty(tableName))
                {
                    UpdateStatus("❌ Please enter a table name");
                    return;
                }

                var columnName = txtQueryColumn.Text.Trim();
                var value = txtQueryValue.Text.Trim();
                
                object queryValue;
                if (int.TryParse(value, out int intVal))
                    queryValue = intVal;
                else if (bool.TryParse(value, out bool boolVal))
                    queryValue = boolVal;
                else
                    queryValue = value;

                var condition = new SimpleCondition(columnName, queryValue, "=");
                var result = client.DeleteRows(tableName, condition);
                
                UpdateStatus($"✅ Rows deleted from '{tableName}'");
                ClearResults();
            }
            catch (Exception ex)
            {
                UpdateStatus($"❌ Error: {ex.Message}");
            }
        }

        private void UpdateRows_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var tableName = txtTableName.Text.Trim();
                if (string.IsNullOrEmpty(tableName))
                {
                    UpdateStatus("❌ Please enter a table name");
                    return;
                }

                var columnName = txtQueryColumn.Text.Trim();
                var value = txtQueryValue.Text.Trim();
                
                object queryValue;
                if (int.TryParse(value, out int intVal))
                    queryValue = intVal;
                else if (bool.TryParse(value, out bool boolVal))
                    queryValue = boolVal;
                else
                    queryValue = value;

                var newValues = new Dictionary<string, object>();
                var updatePairs = txtUpdateValues.Text.Split(',');
                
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

                var condition = new SimpleCondition(columnName, queryValue, "=");
                var result = client.UpdateRows(tableName, condition, newValues);
                
                UpdateStatus($"✅ Rows updated in '{tableName}' with {newValues.Count} new value(s)");
            }
            catch (Exception ex)
            {
                UpdateStatus($"❌ Error: {ex.Message}");
            }
        }

        private void DisplayResults(List<Row> rows)
        {
            if (rows == null || rows.Count == 0)
            {
                ClearResults();
                return;
            }

            var dataTable = new DataTable();
            
            foreach (var key in rows[0].Values.Keys)
            {
                dataTable.Columns.Add(key);
            }

            foreach (var row in rows)
            {
                var dataRow = dataTable.NewRow();
                foreach (var kvp in row.Values)
                {
                    dataRow[kvp.Key] = kvp.Value;
                }
                dataTable.Rows.Add(dataRow);
            }

            dgResults.ItemsSource = dataTable.DefaultView;
        }

        private void ClearResults()
        {
            dgResults.ItemsSource = null;
        }

        private void UpdateStatus(string message)
        {
            txtStatus.Text = $"{DateTime.Now:HH:mm:ss} - {message}";
        }
    }
}
