# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

ElectricalApp is a .NET 6.0 WinForms desktop application for electrical inspection of automotive headliners (顶棚). It integrates barcode scanning, vision inspection (cameras), current measurement, pass/fail judgment, data recording, and ZPL label printing. Communication with external devices (cameras, PLC/upper computer, Zebra printer) uses TCP/IP.

## Build & Run

```bash
# Build (from repository root)
dotnet build ElectricalApp.csproj

# Run
dotnet run --project ElectricalApp.csproj

# Publish (self-contained, win-x64)
dotnet publish ElectricalApp.csproj -c Release -r win-x64 --self-contained
```

No test project exists. Open `ElectricalApp.sln` in Visual Studio 2022 for the designer experience (required for editing `.Designer.cs` files visually).

## Architecture

```
UI Layer (WinForms)  →  Services  →  Helpers/Repository (BaseRepository<T>)  →  MySQL
```

### Startup Flow (`Program.cs`)
1. `DbMigrationHelper.EnsureDatabaseSchema()` — auto-migrates missing DB columns
2. Register GBK encoding provider (for PLC TCP communication)
3. Configure log4net from `log4net.config`
4. Create `Home` form (singleton via `Home.Instance`)
5. Start `TcpListenerService` — async TCP server on configured IP:port
6. Subscribe `CurrentTestReceived` event → marshal to UI thread via `BeginInvoke` → `Home.Instance.Testing()`

### Key Layers

- **Model/** — Dapper.Contrib entity classes with `[Table]` attributes. All inherit `BaseModel` (Id, CreateTime, UpdateTime, IsDeleted) except `BusinessLogModel`.
- **Dto/** — Data transfer objects for inter-layer communication (`CurrentRequestDto` from TCP, `CkResultDto`, `PageDto`).
- **Helpers/** — `BaseRepository<T>` in `MySqlHelper.cs` provides generic CRUD + pagination. Also contains TCP clients (`CameraHelper`, `PrinterHelper`), barcode generation (`BarCodeHelper`), Excel export (`ExcelHelper`), logging (`LogHelper`).
- **Services/** — `TcpListenerService` (TCP server for PLC data), `PrintService` (barcode + template + TCP print), `TemplateService` (ZPL placeholder replacement), `CheckService` (mostly commented out — actual check logic is in `Home.Testing()`).

### Event-Driven Communication
- `TcpListenerService.CurrentTestReceived` → `Home.Instance.Testing()` (cross-thread via `BeginInvoke`)
- `Parameters.OnDataParametersSaved` → `ProductForm` refresh
- `BarCode.OnDataBarCodeSaved` → parent form refresh

### Database
- MySQL 8.0+, connection string in `App.config` under `MySqlConn`
- 5 tables: `Parameter`, `BarCode`, `TestRecord`, `PrintRecord`, `BusinessLog`
- Auto-migration at startup via `DbMigrationHelper` (ALTERs missing columns)
- No DI container — repositories instantiated directly: `new BaseRepository<T>()`

## Configuration (`App.config`)

All device and runtime config lives in `App.config` appSettings:
- `BaseImagePath` — root path for captured images
- Camera: `CameraIp`, `CameraPort01/02`, `CameraCode01/02` (trigger commands), `ProjectCode01/02` (inspection modes)
- Printer: `PrinterIp`, `PrinterPort`, `TemplatePath`
- TCP Listener: `ListenIp`, `ListenPort`
- `AdminPwd` — admin password for protected operations

## Important Patterns & Conventions

- **Chinese language**: Comments, log messages, and UI text are in Chinese. Maintain this convention.
- **GBK encoding**: TCP communication with PLC uses GBK; JSON deserialization uses standard .NET encoding.
- **Excluded legacy files**: `FormHome.*` and `FormMain.*` are present but excluded from compilation via `<Compile Remove=...>` in csproj. Do not modify these.
- **CheckService is inactive**: The `Check()` method body is entirely commented out. The actual inspection logic lives in `Home.Testing()`.
- **ZPL printing**: Label templates use Zebra Programming Language with `[placeholder]` tokens, processed by `TemplateService`.
- **Barcode format**: 15-char Code 39 style — 7 fixed digits + product code + year digit + day-of-year (base-36) + serial (base-36) + check digit (mod-43).
- **Double buffering**: Enabled on key panels to reduce UI flicker during rapid updates.
- **Deployment**: Published app must include `App.config`, `log4net.config`, and `Templates/` folder alongside the executable.
