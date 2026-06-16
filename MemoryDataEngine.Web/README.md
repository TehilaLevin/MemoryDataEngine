# Memory Data Engine - Web Client

A beautiful, modern web-based client for the Memory Data Engine with bright, delicate colors.

## 🎨 Features

- **Beautiful Gradient Design** with purple and bright colors
- **Responsive Layout** that works on all screen sizes
- **All Database Operations**:
  - ➕ Create Table
  - 🗑️ Remove Table
  - ➕ Insert Row
  - 🔍 Query Rows (search by parameters)
  - 🗑️ Delete Rows (by condition)
  - ✏️ Update Rows (by condition)
- **Real-time Results Display** in beautiful tables
- **Status Messages** with color-coded feedback
- **Smooth Animations** and hover effects

## 🚀 How to Run

1. Open terminal in the `MemoryDataEngine.Web` folder
2. Run the command:
   ```bash
   dotnet run
   ```
3. Open your browser and go to: **http://localhost:5000**

## 📖 Usage Guide

### Create Table
1. Enter table name (e.g., "Users")
2. Enter columns: `id:Int, name:String, active:Bool`
3. Click "➕ Create Table"

### Insert Row
1. Enter table name
2. Enter row data: `id:1, name:John, active:true`
3. Click "➕ Insert Row"

### Query Rows (Search by Parameters)
1. Enter table name
2. Enter column name to search (e.g., "id")
3. Enter value to match (e.g., "1")
4. Click "🔍 Query Rows"
5. Results appear in the table below

### Delete Rows
1. Enter table name
2. Enter column name and value to match
3. Click "🗑️ Delete Rows"

### Update Rows
1. Enter table name
2. Enter search column and value (to find rows)
3. Enter new values: `name:Jane, active:false`
4. Click "✏️ Update Rows"

### Remove Table
1. Enter table name
2. Click "🗑️ Remove Table"

## 🎨 Color Scheme

- **Primary Gradient**: Purple to Violet (#667eea → #764ba2)
- **Success**: Green gradient (#11998e → #38ef7d)
- **Danger**: Red gradient (#eb3349 → #f45c43)
- **Info**: Blue gradient (#4facfe → #00f2fe)
- **Warning**: Pink to Yellow gradient (#fa709a → #fee140)
- **Background**: White cards with soft shadows
- **Text**: Clean, readable typography

## ✨ Design Highlights

- Smooth gradient backgrounds
- Rounded corners on all elements
- Hover effects with elevation
- Color-coded status messages
- Beautiful table styling
- Responsive grid layout
- Modern, clean interface

---

**Note**: This web client uses your existing MemoryDataEngine code without any modifications.
