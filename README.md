# Contact Manager (F# / .NET 8 / Windows Forms)

A dark glassmorphism Contact Management System built with F#, .NET 8 (`net8.0-windows`), Windows Forms, GDI+, and `System.Text.Json`.

## Requirements

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (Windows)
- No external NuGet packages required

## Installation & Running

```powershell
dotnet clean
dotnet restore
dotnet build
dotnet run
```

## Features

- **Dark Glassmorphism UI**: Rounded translucent cards, dynamic time-of-day backgrounds (`assets/morning.jpg`, `afternoon.jpg`, `sunset.jpg`, `night.jpg`) or custom image, and smooth 60fps animations (fade-in, slide+cross-fade page transitions, hover glow, sliding row selection, staggered rows, count-up stats, and chart bar animations).
- **Contact Management**: Add, edit, delete, live search (name, phone, email), circular avatars or profile photos, and right-hand detail card.
- **Validation**: Supports Arabic and English names, Egyptian mobile numbers (`010/011/012/015` and `+20` formats), optional email validation, and duplicate phone detection (including `+20` vs `01...`).
- **Statistics**: Total contacts, contacts with email, contacts with phone, contacts added this week, 7-day bar chart, and top email domains.
- **Settings & Data Safety**:
  - Data stored in `%LOCALAPPDATA%\ContactManagementSystem\` (`contacts.json`, `settings.json`, `images/`).
  - Atomic file writes via `.tmp` replacement and automatic `.corrupt.<timestamp>.bak` backup if a JSON file is corrupted.
  - UTF-8 (with BOM) CSV import/export supporting Arabic text, quoted fields, commas, and multiline values.
- **Clock & Weather**: Live clock and async Open-Meteo weather for Cairo, EG with offline fallback.
- **Keyboard Shortcuts**: `Ctrl+N` (Add Contact), `Ctrl+F` (Focus Search), `F5` (Refresh), `Delete` (Delete selected contact).
