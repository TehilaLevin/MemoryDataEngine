# Memory Data Engine - Professional Client

A beautiful and modern WPF client application for the Memory Data Engine.

## 🎨 Features

- **Modern Dark Theme UI** with gradient colors
- **Professional Design** with rounded corners and smooth interactions
- **Complete Database Operations**:
  - Create and remove tables
  - Insert rows
  - Query rows with conditions
  - Update rows
  - Delete rows
- **Real-time Results Display** in a beautiful DataGrid
- **Status Updates** with emoji indicators
- **Intuitive Interface** with clear sections for operations and results

## 🚀 How to Run

### Option 1: Using Visual Studio
1. Open the solution file `MemoryDataEngine.slnx`
2. Set `MemoryDataEngine.Client` as the startup project
3. Press F5 or click Run

### Option 2: Using Command Line
```bash
cd MemoryDataEngine.Client
dotnet run
```

## 📖 Usage Guide

### Creating a Table
1. Enter a table name (e.g., "Users")
2. Define columns in format: `name:Type, name:Type`
   - Example: `id:Int, name:String, active:Bool`
3. Click "➕ Create Table"

### Inserting Data
1. Enter the table name
2. Enter row data in format: `key:value, key:value`
   - Example: `id:1, name:John, active:true`
3. Click "➕ Insert Row"

### Querying Data
1. Enter the table name
2. Enter column name to search (e.g., "id")
3. Enter the value to match (e.g., "1")
4. Click "🔍 Query Rows"
5. Results will appear in the DataGrid

### Updating Data
1. Enter the table name
2. Enter query column and value (to find rows to update)
3. Enter new values in format: `key:value, key:value`
   - Example: `name:Jane, active:false`
4. Click "✏️ Update Rows"

### Deleting Data
1. Enter the table name
2. Enter query column and value (to find rows to delete)
3. Click "🗑️ Delete Rows"

## 🎨 Color Scheme

- **Primary Background**: #1a1a2e (Dark Navy)
- **Secondary Background**: #16213e (Navy Blue)
- **Accent Color**: #0f3460 (Deep Blue)
- **Highlight Color**: #e94560 (Coral Red)
- **Text Color**: White

## 📋 Requirements

- .NET 8.0 or higher
- Windows OS
- Your MemoryDataEngine code (automatically linked as source files)

## ✨ Design Highlights

- Smooth rounded corners on all UI elements
- Hover effects on buttons
- Professional gradient header
- Color-coded status messages
- Responsive layout with scrollable panels
- Modern DataGrid with alternating row colors
- Clean and intuitive user experience

---

**Note**: This client application uses your existing MemoryDataEngine library without any modifications to your original code.
