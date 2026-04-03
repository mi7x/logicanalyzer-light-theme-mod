# LogicAnalyzer Mod — Changes Manual

Instructions for applying all UI modifications to a future version of the LogicAnalyzer software.
These changes were developed against Avalonia UI 11.2.3 on .NET 8.0, Linux x64 (X11).

---

## Overview of Changes

1. **Light Theme Conversion** — Switch from dark to light theme across the entire application
2. **Keyboard Shortcuts** — Add keyboard shortcuts on MainWindow and CaptureDialog
3. **Focus Recovery (X11 Fix)** — Restore keyboard focus after modal dialogs close (X11 WM bug workaround)
4. **Debug Logging** — Console.WriteLine diagnostics for focus/keyboard troubleshooting
5. **Auto-Reconnect Last Device** — Remember last connected serial device and auto-connect on startup
2. **Keyboard Shortcuts** — Add keyboard shortcuts on MainWindow and CaptureDialog
3. **Focus Recovery (X11 Fix)** — Restore keyboard focus after modal dialogs close (X11 WM bug workaround)
4. **Debug Logging** — Console.WriteLine diagnostics for focus/keyboard troubleshooting

---

## 1. Light Theme Conversion

### 1.1 App.axaml — Set Global Theme

Add `RequestedThemeVariant="Light"` to the `<Application>` tag:

```xml
<Application xmlns="https://github.com/avaloniaui"
    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
    x:Class="LogicAnalyzer.App"
    RequestedThemeVariant="Light">
```

### 1.2 Classes/AnalyzerColors.cs — Adjust Colors for Light Background

These colors are used by the custom-drawn sample viewer, channel viewer, and annotation viewer controls.

**BgChannelColors** — Change from dark grays to light grays:
```csharp
public static Color[] BgChannelColors = new Color[]    
{
    Color.FromRgb(245,245,245),  // #F5F5F5 - Light gray
    Color.FromRgb(232,232,232),  // #E8E8E8 - Slightly darker gray
};
```

**TxtColor** — Change from White to Black:
```csharp
public static Color TxtColor = Colors.Black;
```

**UserLineColor** — Change from a light color (was Cyan or White) to DarkCyan for visibility on light bg:
```csharp
public static Color UserLineColor = Colors.DarkCyan;
```

**Palette** — Ensure all 64 palette colors have sufficient contrast against light backgrounds. The current palette uses saturated colors like `#FF7333`, `#33FF57`, `#3357FF`, etc. — these work on both dark and light.

**ErrorColor** — Stays `Colors.Red` (works on light).

### 1.3 SampleViewer.axaml.cs — Trigger and Burst Line Colors

Ensure these are dark enough for light background:
```csharp
Color triggerLineColor = Colors.Black;
Color burstLineColor = Colors.DarkBlue;
```

### 1.4 Remove Dark Background from Dialog AXAML Files

The original code has `Background="#383838"` on several dialog root panels. **Remove** all `Background="#383838"` attributes from these files — let the FluentTheme Light variant provide the default background:

- `Dialogs/AboutDialog.axaml`
- `Dialogs/AnalyzerInfoDialog.axaml`
- `Dialogs/CaptureDialog.axaml`
- `Dialogs/ColorPickerDialog.axaml`
- `Dialogs/CreateSamplesDialog.axaml`
- `Dialogs/MeasureDialog.axaml`
- `Dialogs/MultiComposeDialog.axaml`
- `Dialogs/MultiConnectDialog.axaml`
- `Dialogs/NetworkDialog.axaml`
- `Dialogs/NetworkSettingsDialog.axaml`
- `Dialogs/SelectedRegionDialog.axaml`
- `Dialogs/ShiftChannelsDialog.axaml`
- `Dialogs/SignalComposerDialog.axaml`
- `Dialogs/SplashScreen.axaml`

Also check and remove from controls:
- `Controls/SigrokDecoderManager.axaml`
- `Controls/SigrokDecoderOptions.axaml`

Search for `Background="#383838"` in all .axaml files and remove the attribute.

### 1.5 Semi-transparent Background Overlays

The following files use semi-transparent backgrounds (`#10000000`, `#08000000`) for subtle section separation. These are compatible with both light and dark themes and should be **kept as-is**:

- `MainWindow.axaml` — Lines with `Background="#10000000"` and `Background="#08000000"`
- `CaptureDialog.axaml` — Similar semi-transparent backgrounds

### 1.6 Light-Colored Panel/Section Backgrounds in Dialogs

Some dialogs have light-gray hardcoded backgrounds that work with the light theme:
- `ChannelSampleMaker.axaml`: `#E8E8E8`, `#F0F0F0`
- `CreateSamplesDialog.axaml`: `#F5F5F5`
- `SelectedRegionDialog.axaml`: `#F0F0F0`
- `MeasureDialog.axaml`: `#F5F5F5`
- `ShiftChannelsDialog.axaml`: `#E0E0E0`, `#CCE5FF`

These are intentional and compatible with light theme.

---

## 2. Keyboard Shortcuts

### 2.1 MainWindow — Button Labels (MainWindow.axaml)

Update button text to show shortcut hints:

```xml
<Button Name="btnRepeat" IsEnabled="False" Margin="10,0,10,0">Repeat last capture   F5</Button>
<Button Name="btnCapture" IsEnabled="False">Capture   F8</Button>
<Button Name="btnAbort" IsEnabled="False" Margin="10,0,0,0">Abort   Esc</Button>
```

### 2.2 MainWindow — KeyDown Handler (MainWindow.axaml.cs)

Register a tunneling key handler in the constructor (after `InitializeComponent()`):

```csharp
// Ctrl+Arrow, F5/F8/Esc navigation (handledEventsToo for controls that consume keys)
AddHandler(InputElement.KeyDownEvent, MainWindow_KeyDown, handledEventsToo: true);
```

The handler method:

```csharp
private void MainWindow_KeyDown(object? sender, Avalonia.Input.KeyEventArgs e)
{
    Console.WriteLine($"[KeyDown] Key={e.Key} Mod={e.KeyModifiers} Source={e.Source?.GetType().Name} Focused={FocusManager?.GetFocusedElement()?.GetType().Name ?? "null"}");
    // F5/F8/Esc hotkeys (no modifiers)
    if (e.KeyModifiers == Avalonia.Input.KeyModifiers.None)
    {
        if (e.Key == Key.F5 && btnRepeat.IsEnabled)
        {
            btnRepeat_Click(btnRepeat, new RoutedEventArgs());
            e.Handled = true;
            return;
        }
        if (e.Key == Key.F8 && btnCapture.IsEnabled)
        {
            btnCapture_Click(btnCapture, new RoutedEventArgs());
            e.Handled = true;
            return;
        }
        if (e.Key == Key.Escape && btnAbort.IsEnabled)
        {
            btnAbort_Click(btnAbort, new RoutedEventArgs());
            e.Handled = true;
            return;
        }
    }

    // Ctrl+Q quit
    if (e.KeyModifiers == Avalonia.Input.KeyModifiers.Control && e.Key == Key.Q)
    {
        Close();
        e.Handled = true;
        return;
    }

    // Ctrl+Arrow and Shift+Arrow navigation (existing code for sample scrolling/zooming)
    // ... keep existing Ctrl+Left/Right/Up/Down and Shift+Left/Right/Up/Down handlers ...
}
```

**Key design decisions:**
- Use `AddHandler` with `handledEventsToo: true` because child controls (TextBox, etc.) consume KeyDown events
- Check `btnXxx.IsEnabled` before invoking — prevents triggering shortcuts when buttons are disabled
- F5/F8 only fire with no modifiers to avoid conflict with Ctrl/Shift combos
- Esc for Abort only fires when Abort is enabled (during active capture), so it won't interfere with other Esc usage

### 2.3 CaptureDialog — Button Labels (CaptureDialog.axaml)

Update the bottom button row:

```xml
<Button Name="btnReset" HorizontalAlignment="Left" Margin="10,0,0,0">Reset   F12</Button>
<Button Name="btnAccept">Accept   F8</Button>
<Button Name="btnCancel" Margin="10,0,10,0">Cancel   Esc</Button>
```

### 2.4 CaptureDialog — Hotkeys (CaptureDialog.axaml.cs)

In the constructor, after `InitializeComponent()`:

```csharp
Focusable = true;

// F8 for Accept, F12 for Reset via HotKeyManager
HotKeyManager.SetHotKey(btnAccept, new KeyGesture(Key.F8));
HotKeyManager.SetHotKey(btnReset, new KeyGesture(Key.F12));

// Escape for Cancel — handled via AddHandler tunnel instead of HotKeyManager
// to prevent double-close (Avalonia dialogs have built-in Esc handling)
AddHandler(InputElement.KeyDownEvent, (sender, e) =>
{
    if (e.Key == Key.Escape && e.KeyModifiers == KeyModifiers.None)
    {
        btnCancel_Click(this, EventArgs.Empty);
        e.Handled = true;
    }
}, RoutingStrategies.Tunnel, handledEventsToo: true);

// Ensure dialog gets focus on open
Opened += (_, _) => Focus();
```

**Key design decisions:**
- `Focusable = true` is required on the dialog for it to receive keyboard focus
- Escape must NOT use `HotKeyManager.SetHotKey` — Avalonia dialogs already have built-in Esc→Close behavior which would cause a double-close. Instead, use `AddHandler` with `RoutingStrategies.Tunnel` and `handledEventsToo: true` to intercept Esc before the built-in handler
- The `Opened += Focus()` ensures the dialog has logical focus immediately

### 2.5 CaptureDialog — Ctrl Modifier for Increment (CaptureDialog.axaml.cs)

Override `OnKeyDown` to change NumericUpDown increments when Ctrl is held:

```csharp
protected override void OnKeyDown(KeyEventArgs e)
{
    if (e.KeyModifiers.HasFlag(KeyModifiers.Control))
    {
        nudPreSamples.Increment = 512;
        nudPostSamples.Increment = 512;
        nudFrequency.Increment = 1000000;
    }
    else
    {
        nudPreSamples.Increment = 1;
        nudPostSamples.Increment = 1;
        nudFrequency.Increment = 1;
    }
}
```

---

## 3. Focus Recovery After Modal Dialogs (X11 Workaround)

### 3.1 Problem

On Linux X11, when a modal dialog (ShowDialog) closes, the parent window does NOT receive the `Activated` event from the window manager. This means:
- `IsActive` remains `false`
- `FocusManager.GetFocusedElement()` returns `null`
- Keyboard shortcuts stop working until the user clicks on the window

### 3.2 Solution — EnsureFocus + RestoreFocusAfterDialog

Add these two methods to `MainWindow.axaml.cs`:

```csharp
private void EnsureFocus()
{
    if (FocusManager?.GetFocusedElement() == null)
        btnOpenClose.Focus();
}

/// Call after any ShowDialog returns to restore keyboard focus on X11.
/// The WM may not send activation events after modal dialog close.
private void RestoreFocusAfterDialog()
{
    Console.WriteLine($"[RestoreFocusAfterDialog] called, IsActive={IsActive}");
    // Deferred: give the WM time to process the dialog close
    Dispatcher.UIThread.Post(() =>
    {
        Console.WriteLine($"[RestoreFocusAfterDialog] deferred: IsActive={IsActive} FocusedElement={FocusManager?.GetFocusedElement()?.GetType().Name ?? "null"}");
        Activate();
        EnsureFocus();
        Console.WriteLine($"[RestoreFocusAfterDialog] after fix: IsActive={IsActive} FocusedElement={FocusManager?.GetFocusedElement()?.GetType().Name ?? "null"}");
    }, DispatcherPriority.Background);
}
```

**Key design decisions:**
- `Dispatcher.UIThread.Post` with `DispatcherPriority.Background` defers the fix to after the WM has finished processing the dialog close
- `Activate()` tells the WM to activate/focus the window
- `EnsureFocus()` sets logical focus to `btnOpenClose` (a button that's always visible) if nothing else has focus
- `btnOpenClose` was chosen as the focus target because it's always present in the UI

### 3.3 Wire RestoreFocusAfterDialog to All ShowDialog Calls

**CRITICAL**: Every `await xxx.ShowDialog(this)` call in MainWindow.axaml.cs must be followed by `RestoreFocusAfterDialog()`. There are ~13 ShowDialog calls.

**Pattern for simple ShowDialog (void return):**
```csharp
await dlg.ShowDialog(this);
RestoreFocusAfterDialog();
```

**Pattern for ShowDialog with bool result (if/else):**
```csharp
var result = await dlg.ShowDialog<bool>(this);
RestoreFocusAfterDialog();

if (result)
{
    // ... handle accept ...
}
```

**Pattern for ShowDialog with negated check and early return:**
```csharp
var result = await dlg.ShowDialog<bool>(this);
RestoreFocusAfterDialog();

if (!result)
    return null;
```

**Important**: RestoreFocusAfterDialog() must be called on BOTH the accept AND cancel paths. Don't put it inside the `if` block — put it right after the ShowDialog call, before any branching.

**ShowDialog call locations to wire** (search for `ShowDialog` in MainWindow.axaml.cs):
- AnalyzerInfoDialog (LblInfo_PointerPressed)
- ColorPickerDialog (color picker click handler)
- AboutDialog (MnuAbout_Click)
- ShiftChannelsDialog (SampleMarker_ShiftSamples)
- CaptureDialog + CreateSamplesDialog (MnuNew_Click — has 2 ShowDialog calls)
- CreateSamplesDialog (insert samples handler)
- MeasureDialog (measure handler)
- NetworkSettingsDialog (MnuNetSettings_Click)
- MultiConnectDialog (BeginMultidevice)
- NetworkDialog (BeginNetwork)
- MultiComposeDialog (BeginAutodetect)
- CaptureDialog (btnCapture_Click)

### 3.4 Activated Handler

Also add this in the MainWindow constructor to handle normal window reactivation:

```csharp
Activated += (_, _) => Dispatcher.UIThread.Post(() =>
{
    var fe = FocusManager?.GetFocusedElement();
    Console.WriteLine($"[FOCUS on Activated] FocusedElement={fe?.GetType().Name ?? "null"} IsActive={IsActive}");
    EnsureFocus();
    var fe2 = FocusManager?.GetFocusedElement();
    Console.WriteLine($"[FOCUS after EnsureFocus()] FocusedElement={fe2?.GetType().Name ?? "null"}");
}, DispatcherPriority.Background);
```

### 3.5 CaptureCompleted Handler

Also call `EnsureFocus()` at the end of `Driver_CaptureCompleted` to restore focus after a capture finishes.

---

## 4. Debug Logging

Console.WriteLine debug lines are intentionally kept in the code for future troubleshooting. They output to the terminal when the app is launched from a console (`./LogicAnalyzer`).

**Log tags and their meanings:**
- `[FOCUS on Activated]` — Window received Activated event, shows current focused element
- `[FOCUS after EnsureFocus()]` — Result of EnsureFocus after Activated event
- `[KeyDown]` — Every key press: key, modifiers, source control, focused element
- `[RestoreFocusAfterDialog] called` — RestoreFocusAfterDialog was invoked, shows IsActive
- `[RestoreFocusAfterDialog] deferred` — The deferred post is executing, shows state before fix
- `[RestoreFocusAfterDialog] after fix` — State after Activate() + EnsureFocus()
- `[FOCUS after dialog cancel]` — CaptureDialog was cancelled, shows focus state
- `[FOCUS after dialog accept]` — CaptureDialog was accepted, shows focus state

---

## 5. Build & Deploy

```bash
cd Software/LogicAnalyzer/LogicAnalyzer
dotnet publish -c Release -r linux-x64 --self-contained true
cp -rf bin/Release/net8.0/linux-x64/publish/* /path/to/deploy/
```

---

## 6. Summary of Modified Files

| File | Changes |
|------|---------|
| `App.axaml` | `RequestedThemeVariant="Light"` |
| `MainWindow.axaml` | Button labels with shortcut hints (F5, F8, Esc) |
| `MainWindow.axaml.cs` | KeyDown handler (F5/F8/Esc/Ctrl+Q), EnsureFocus, RestoreFocusAfterDialog, Activated handler, OnOpened override, SaveLastDevice, TryAutoReconnect, debug logging |
| `CaptureDialog.axaml` | Button labels with shortcut hints (F8, Esc, F12), window height 680→780, Sample Limits info panel |
| `CaptureDialog.axaml.cs` | HotKeyManager (F8/F12), Tunnel AddHandler (Esc), Focusable, Focus on Opened, Ctrl+increment, UpdateLimitsDisplay() |
| `Classes/AnalyzerColors.cs` | Light-theme colors: BgChannelColors, TxtColor, UserLineColor |
| `Controls/SampleViewer.axaml.cs` | triggerLineColor=Black, burstLineColor=DarkBlue |
| `Dialogs/*.axaml` (14 files) | Removed `Background="#383838"` |
| `Controls/SigrokDecoder*.axaml` (2 files) | Removed `Background="#383838"` |
| `Dialogs/MessageDialog.axaml` | **NEW** — Custom message dialog with keyboard support |
| `Dialogs/MessageDialog.axaml.cs` | **NEW** — Esc/Enter handling, focus management |
| `Extensions/WindowExtensions.cs` | ShowError/ShowInfo/ShowConfirm use MessageDialog instead of MsBox, RestoreOwnerFocus after close |

---

## 7. Auto-Reconnect Last Device

### 7.1 Overview

When the user connects to a serial device, the device's serial number is saved to `lastDevice.json`. On the next startup, the app detects all connected devices, checks if any match the saved serial number, and silently auto-connects. Only serial devices are supported (not Network or Multidevice connections).

### 7.2 SaveLastDevice Method (MainWindow.axaml.cs)

Add this method:

```csharp
private void SaveLastDevice(PortItem? port)
{
    if (port == null)
        return;

    // Only save for serial port devices (not Network or Multidevice)
    if (port.Port == "Network" || port.Port == "Multidevice")
        return;

    // For Autodetect or direct serial, save the serial number if available
    string? serialNumber = port.SerialNumber;

    if (port.Port == "Autodetect")
    {
        // For autodetect, look up serial number from detected devices
        var detected = DeviceDetector.Detect();
        if (detected.Length == 1)
            serialNumber = detected[0].SerialNumber;
    }

    if (!string.IsNullOrEmpty(serialNumber))
    {
        AppSettingsManager.PersistSettings("lastDevice.json", serialNumber);
        Console.WriteLine($"[AutoReconnect] Saved last device: {serialNumber}");
    }
}
```

### 7.3 Call SaveLastDevice After Successful Connection

In `btnOpenClose_Click`, inside the `try` block where `port` is in scope, after the driver is successfully created:

```csharp
if (driver != null)
{
    driver.CaptureCompleted += Driver_CaptureCompleted;
    lblBootloader.IsVisible = true;
    lblInfo.IsVisible = true;
    SaveLastDevice(port);  // <-- ADD THIS LINE
}
```

### 7.4 TryAutoReconnect Method (MainWindow.axaml.cs)

Add this method:

```csharp
private async void TryAutoReconnect()
{
    Console.WriteLine("[AutoReconnect] TryAutoReconnect called");
    try
    {
        var lastSerial = AppSettingsManager.GetSettings<string>("lastDevice.json");
        Console.WriteLine($"[AutoReconnect] Read lastDevice.json: '{lastSerial}'");
        if (string.IsNullOrEmpty(lastSerial))
        {
            Console.WriteLine("[AutoReconnect] No last device saved, skipping");
            return;
        }

        Console.WriteLine($"[AutoReconnect] Looking for last device with serial: {lastSerial}");

        var detected = DeviceDetector.Detect();
        Console.WriteLine($"[AutoReconnect] Detected {detected.Length} device(s): ...");

        var match = detected.FirstOrDefault(d => d.SerialNumber == lastSerial);

        if (match == null)
        {
            Console.WriteLine("[AutoReconnect] Last device not found among detected devices");
            return;
        }

        Console.WriteLine($"[AutoReconnect] Found last device on {match.PortName}, connecting...");

        driver = await BeginSerial(match.PortName);

        if (driver != null)
        {
            driver.CaptureCompleted += Driver_CaptureCompleted;
            lblBootloader.IsVisible = true;
            lblInfo.IsVisible = true;
            lblConnectedDevice.Text = driver.DeviceVersion;
            ddPorts.IsEnabled = false;
            btnRefresh.IsEnabled = false;
            btnOpenClose.Content = "Close device";
            btnCapture.IsEnabled = true;
            btnRepeat.IsEnabled = true;
            mnuSettings.IsEnabled = driver.DriverType == AnalyzerDriverType.Serial
                && (driver.DeviceVersion?.Contains("WIFI") ?? false);
            tmrPower.Change(30000, Timeout.Infinite);
            Console.WriteLine($"[AutoReconnect] Successfully connected to: {driver.DeviceVersion}");
        }
        else
        {
            Console.WriteLine("[AutoReconnect] Connection attempt returned null driver");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[AutoReconnect] Failed: {ex.Message}");
    }
}
```

### 7.5 Trigger Auto-Reconnect on Window Open

**CRITICAL GOTCHA**: `PersistableWindowBase.OnOpened()` does NOT call `base.OnOpened()`, so the `Opened` event is never raised on `MainWindow`. You MUST use an `OnOpened` override instead of subscribing to the `Opened` event.

Add this override to MainWindow:

```csharp
protected override void OnOpened(EventArgs e)
{
    base.OnOpened(e);
    TryAutoReconnect();
}
```

Do **NOT** use `Opened += (_, _) => TryAutoReconnect()` — it will never fire because `PersistableWindowBase` suppresses the event.

### 7.6 Storage

The serial number is persisted via `AppSettingsManager.PersistSettings("lastDevice.json", serialNumber)` which saves to `~/.config/LogicAnalyzer/lastDevice.json` (on Linux) using Newtonsoft.Json with `TypeNameHandling.All`.

### 7.7 Debug Logging Tags

- `[AutoReconnect] TryAutoReconnect called` — method was invoked
- `[AutoReconnect] Read lastDevice.json: '<serial>'` — what was read from file
- `[AutoReconnect] No last device saved, skipping` — no saved device
- `[AutoReconnect] Looking for last device with serial: <serial>` — searching
- `[AutoReconnect] Detected N device(s): <port> (<serial>), ...` — detected devices list
- `[AutoReconnect] Found last device on <port>, connecting...` — match found
- `[AutoReconnect] Successfully connected to: <version>` — success
- `[AutoReconnect] Last device not found among detected devices` — no match
- `[AutoReconnect] Connection attempt returned null driver` — connection failed
- `[AutoReconnect] Failed: <message>` — exception occurred
- `[AutoReconnect] Saved last device: <serial>` — device saved on connect

---

## 8. Custom Message Dialog with Keyboard Shortcuts

### 8.1 Problem

MsBox.Avalonia's `GetMessageBoxCustom` dialog did not receive keyboard focus on X11 — pressing Esc sent the KeyDown event to MainWindow instead of the message box. The `IsCancel = true` property on `ButtonDefinition` had no effect because the dialog window never had focus.

### 8.2 Solution — Custom MessageDialog

Created a new `Dialogs/MessageDialog.axaml` + `Dialogs/MessageDialog.axaml.cs` that replaces MsBox for error/info/confirm dialogs. Full control over keyboard handling and focus.

**MessageDialog.axaml**: Simple Window with a TextBlock for the message and a StackPanel for dynamically added buttons. `Focusable="True"`, `WindowStartupLocation="CenterOwner"`, `SizeToContent="WidthAndHeight"`.

**MessageDialog.axaml.cs**:
- `AddHandler(InputElement.KeyDownEvent, ..., RoutingStrategies.Tunnel, handledEventsToo: true)` — captures Esc and Enter
- **Esc** closes the dialog with the cancel button's result
- **Enter** closes the dialog with the default button's result
- `OnOpened` calls `this.Focus()` to ensure keyboard focus on X11
- Static factory method `MessageDialog.Create(title, message, buttons...)` builds the dialog with any number of buttons
- Each button tuple: `(string Label, bool IsDefault, bool IsCancel)`

### 8.3 WindowExtensions.cs Updates

Replaced MsBox usage with MessageDialog:

```csharp
// ShowError / ShowInfo
var dlg = MessageDialog.Create(Title, Text,
    ("Okay   Esc", true, true));
await dlg.ShowDialog(Window);

// ShowConfirm
var dlg = MessageDialog.Create(Title, Text,
    ("Yes", true, false),
    ("No   Esc", false, true));
await dlg.ShowDialog(Window);
return dlg.Result == "Yes";
```

### 8.4 Focus Restoration After Message Dialog

Added `RestoreOwnerFocus(Window)` helper in WindowExtensions.cs that runs after every message dialog closes:

```csharp
private static void RestoreOwnerFocus(Window owner)
{
    Dispatcher.UIThread.Post(() =>
    {
        owner.Activate();
        if (owner.FocusManager?.GetFocusedElement() == null)
            owner.Focus();
    }, DispatcherPriority.Background);
}
```

This is called automatically inside `ShowError`, `ShowInfo`, and `ShowConfirm` — no per-call-site wiring needed.

### 8.5 Debug Logging Tags

- `[MessageDialog] Opened and focused` — dialog window opened and received focus
- `[MessageDialog KeyDown] Key=<key>` — key press received by the dialog

---

## 9. Sample Limits Info Panel in Capture Settings

### 9.1 Overview

Added a "Sample Limits (current device)" info panel to the Capture Settings dialog, showing the actual pre/post/total sample limits for all 3 channel modes. Values are dynamic — they come from the connected device's `driver.GetDeviceInfo().ModeLimits`.

### 9.2 CaptureDialog.axaml Changes

- Window height increased from 680 → 780 px
- Grid changed from 3 rows to 4 rows: `RowDefinitions="1*,14*,Auto,0.7*"`
- New row 2: `Border` containing a `Grid` with labeled columns (Pre, Post, Max Total) and 3 rows for Ch 1–8, Ch 9–16, Ch 17–24
- TextBlocks named `lblLimitsPre0/1/2`, `lblLimitsPost0/1/2`, `lblLimitsTotal0/1/2` for dynamic updates
- Buttons row moved to Grid.Row="3"

### 9.3 CaptureDialog.axaml.cs — UpdateLimitsDisplay Method

```csharp
private void UpdateLimitsDisplay()
{
    var info = driver.GetDeviceInfo();
    var modeLimits = info.ModeLimits;
    // Updates labels for each mode with formatted min–max ranges
}
```

Called from `CheckMode()` which runs when channels are toggled.

### 9.4 How Limits Are Calculated (driver internals)

Limits come from `AnalyzerDriverBase.GetLimits()`:
```
totalSamples = BufferSize / mode_divisor  (1 for 8ch, 2 for 16ch, 4 for 24ch)
MaxPreSamples  = totalSamples / 10
MaxPostSamples = totalSamples - 2
MaxTotalSamples = MinPreSamples + MaxPostSamples
```

`BufferSize` is device-specific (reported by hardware). **Note:** `SampleModes.cs` contains hardcoded values that are NOT used by the driver — the actual limits are always computed dynamically.

---

## 10. Gotchas and Lessons Learned

1. **Do NOT use `HotKeyManager.SetHotKey` on MainWindow buttons** — it can interfere with device connection logic in the Click event handlers. Use `AddHandler` with direct event handling instead.

2. **Do NOT use `HotKeyManager` for Escape on dialogs** — Avalonia dialogs have built-in Esc→Close behavior. Using HotKeyManager for Esc causes double-close. Use `AddHandler(Tunnel, handledEventsToo)` instead.

3. **Do NOT set `Focusable = true` on MainWindow** — it can cause focus management problems. Only set it on dialogs like CaptureDialog.

4. **X11 does not send Activated events after modal dialog close** — this is a platform behavior, not an Avalonia bug. The `RestoreFocusAfterDialog` workaround with deferred `Activate()` + `EnsureFocus()` is required.

5. **Use `DispatcherPriority.Background`** for deferred focus operations — this ensures the WM has processed the dialog close before we try to activate.

6. **`btnOpenClose` is used as the fallback focus target** because it's always visible and present. If this button is renamed or removed in future versions, update `EnsureFocus()`.

7. **`PersistableWindowBase.OnOpened()` does NOT call `base.OnOpened()`** — so the `Opened` event is never raised on windows inheriting from it. Always use `OnOpened` override instead of `Opened +=` event subscription for code that must run when the window opens.

8. **MsBox.Avalonia custom dialogs don't receive keyboard focus on X11** — the `IsCancel`/`IsDefault` properties on `ButtonDefinition` are ineffective because the dialog window never gets focus. Use a custom dialog with explicit `AddHandler(Tunnel)` and `this.Focus()` in OnOpened instead.

9. **`SampleModes.cs` values are NOT used by the driver** — the actual sample limits come from `AnalyzerDriverBase.GetLimits()` which calculates dynamically from the device's `BufferSize`. Don't hardcode limits from SampleModes.cs in UI displays.
