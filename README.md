# Bütçem (BudgetBuddy)

A console-based perssonal finance tracker built with **C3 and .NET 10**.
Track income and expenses, get category reports, set budget limits and export your data to Excel.


## Features
- Add, list and delete income/expense records
- Balance, total income and total expense summary
- Filter by category, type, or search by keyword
- Category-based spending report with percentage bars ('Dictionary')
- Budget limits with warnings at %80 and when exceeded
- Persistent storage with JSON (data survives restarts)
- CSV export, opens directly in Excel

## Screenshots
| Main Menu | Transaction List |
|---|---|
| ![menu](screenshots/menu.png) | ![list](screenshots/list.png) |

| Category Report | Budget Status |
|---|---|
| ![report](screenshots/report.png) | ![budget](screenshots/budget.png) |

| CSV Export in Excel |
|---|
| ![CSV](screenshots/csv-exports.png) |

## Technologies
- C# / .NET 10
- Visual Studio 2022
- OOP (classes, enums, encapsulation)
- Collections: 'List', 'Dictionary'
- 'System.Text.Json' for persistence
- File I/O with exception handling

## Project Structure
'''
BudgetBuddy
|--Models
|  |--Transaction.cs
|  |--TransactionType.cs
|--Services
|  |--TransactionManager.cs    # business logic
|  |--BudgetManager.cs         # budget limits
|  |--FileStorage.cs           # JSON persistence
|  |--CsvExporter.cs           # CSV export
|__ Program.cs                 # console menü

'''
Logic is separated from the UI, so a GUI can be added without touching 'Services'.

## Installation
'''bash
git clone https://github.com/esmaarslan-dev/BudgetBuddy-CSharp.git
cd BudgetBuddy-CSharp/BudgetBuddy
dotnet run

'''
Or open the '.sln' file in Visual Studio and press **F5**.

## What I Learned
- Separating responsibilities (Model / Service / UI)
- Using 'Dictionary' for grouping and fast lookups
- Validating user input with 'TryParse'
- Handling file errors with 'try-catch'
- Debugging real issues: misplaced 'return', field shadowing, brace mismatches

## Roadmap
- [✅] Add / list / delete transactions
- [✅] JSON persistence
- [✅] Filtering and search
- [✅] Category report
- [✅] Budget limit warnings
- [✅] CSV export
- [  ] Monthly summary
- [  ] GUI version (WinForms) 




