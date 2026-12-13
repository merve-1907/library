# Library Automation UI & Coding Standard

Follow these rules for **all** WinForms forms, controls, and database code in this project.

## 1. Visual Theme: Warm Library Wood & Parchment

All colors, fonts, and control styles are centralized in [`UiTheme.cs`](./UiTheme.cs). Never hardcode unrelated colors (such as default system grays or bright neon blues) when creating new forms.

| Token | Hex | RGB | Usage |
|---|---|---|---|
| `WalnutDark` | `#3E2723` | `62, 39, 35` | Left navigation sidebar, top brand banners |
| `OakMedium` | `#5D4037` | `93, 64, 55` | `DataGridView` headers, sidebar hover, secondary dark accents |
| `WarmCedar` | `#8D5524` | `141, 85, 36` | Primary action buttons, active sidebar item |
| `CedarHover` | `#A56936` | `165, 105, 54` | Primary button hover state |
| `ParchmentBg` | `#F7F1E5` | `247, 241, 229` | Form and main workspace background |
| `CreamCard` | `#FFFDF8` | `255, 253, 248` | Cards, top header bar, input backgrounds, grid cells |
| `LinenAlt` | `#EFE6D5` | `239, 230, 213` | Grid selection fill, subtle highlights |
| `LinenRow` | `#FAF5EC` | `250, 245, 236` | Alternating `DataGridView` row background |
| `TanBorder` | `#D7C7B2` | `215, 199, 178` | Card borders, dividers, secondary button borders, grid lines |
| `InkDark` | `#2C1E16` | `44, 30, 22` | Primary body and heading text |
| `InkMuted` | `#6D5B4F` | `109, 91, 79` | Subtitles, secondary labels, helper hints |
| `LightCream` | `#FFFDF8` | `255, 253, 248` | Text on `WalnutDark`, `OakMedium`, `WarmCedar`, or `MahoganyRed` |
| `ForestGreen` | `#2E6F40` | `46, 111, 64` | Positive state (`Rafta`, paid, zero fines) |
| `AmberOchre` | `#B87333` | `184, 115, 51` | Warning state (`Beklemede`, due soon, recalled) |
| `MahoganyRed` | `#9E3B33` | `158, 59, 51` | Overdue items, unpaid fines, logout / destructive buttons |

## 2. Typography (`Segoe UI`)

- **Title:** `Segoe UI`, `15pt`, `Bold`
- **Section / Card Header:** `Segoe UI`, `11pt`, `Bold`
- **Body / Inputs / Grid Cells:** `Segoe UI`, `9.5pt`, `Regular`
- **Buttons / Active Nav / Grid Headers:** `Segoe UI`, `9.5pt`, `Bold`
- **Caption / Helper Text:** `Segoe UI`, `8.5pt`, `Regular`

## 3. WinForms Layout & Designer Rules

1. **Keep Visual Studio Form Designer working:**
   - Every form must keep a **parameterless constructor** (`public MyForm() : this(null) { }` if a constructor takes parameters) so the VS Designer can open it.
   - Declare and lay out controls inside `*.Designer.cs` (`InitializeComponent()`). Apply runtime theme polish via `UiTheme` helpers in the form constructor / `Load` handler.
   - Multi-section forms use a left `WalnutDark` sidebar (`Width ~ 225px`) + top `CreamCard` header bar (`Height ~ 58px`) + `ParchmentBg` content area with a `TabControl`. Keep tab headers visible in Designer and hide them at runtime with `UiTheme.HideTabHeaders(tabControl)`.
2. **Language:** All user-facing UI labels, button texts, grid column headers, and error messages must be in **Turkish**.
3. **Standard Styling Calls:** Always style buttons (`StylePrimaryButton`, `StyleSecondaryButton`, `StyleDangerButton`, `StyleSidebarButton`), links (`StyleLinkLabel`), grids (`StyleGrid`), cards (`StyleCard`), and inputs (`StyleTextBox`, `StyleComboBox`) through `UiTheme`.
4. **Confirmation Dialogs:** Use `UiTheme.ConfirmAction` (standard important actions) and `UiTheme.ConfirmDanger` (deletes, recalls, rejections, bulk expirations, resets, damaged returns) after validating inputs and grid selections. Never place raw `MessageBoxButtons.YesNo` calls in Forms or `UserControl`s; both helpers default to `MessageBoxDefaultButton.Button2` (`Hayır`).

## 4. Technical & Database Rules

- **Target Framework:** `.NET Framework 4.7.2` (C# 7.3). Do **not** use C# 8+ syntax (`using var`, `??=`, switch expressions, nullable reference annotations).
- **Database Access:** All SQL connections, parameterized queries, and stored procedure calls belong strictly inside `DatabaseFunctions.cs`. Never put SQL strings inside Form code-behind files.
- **Error Handling:** Wrap database calls in Forms with `try/catch` and display `DatabaseFunctions.GetErrorMessage(ex)`.
