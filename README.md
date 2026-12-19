# X2M v0.1.0 — DirectX XInput test build

Windows 10/11. This is a native Windows Forms application using Microsoft's
DirectX XInputGetState from xinput1_4.dll, falling back to xinput9_1_0.dll.
No Python, browsers, NuGet packages or external libraries required.

## Build and test

Extract the ZIP, then double-click **Build-and-Run.cmd**. It uses the Windows
.NET Framework C# compiler to produce X2M.exe in the extracted folder and launches it.
Subsequently launch X2M.exe directly. Source code is X2M.cs.
The compiler must be available on the local Windows machine (.NET Framework 4.x).
If Windows warns about an unrecognised download, inspect the source and batch file
before deciding whether to run these files.

Connect or pair your Xbox controller with Windows. Select the online controller
slot. Keep the X2M window focused for the initial test.

- Both sticks show live X/Y movement and raw signed values (-32768 to 32767).
- LT/RT fill independently along the curved outline, raw 0–255 and normalized 0–1.
- LB/RB, A/B/X/Y, D-pad, L3/R3 and Start/Back are digital.
- Four XInput slots, hot-plug scan twice a second; selected input polls at ~60 Hz
  (subject to Windows Forms timer scheduling).
- Standard XInputGetState does not expose the Guide/Xbox button; it is decorative.
- No filtering, deadzones, remapping or MIDI in this version.

## Diagnostics

Run `Build-and-Run.cmd --self-test` for structure size/offset and axis normalization checks.
Run `Build-and-Run.cmd --demo` for labelled simulated controller movement (not hardware).

## Acceptance checklist

1. Pair/unpair and reconnect: status and selected controller must update.
2. Move each stick through all directions, including diagonals.
3. Press LT and RT independently, then both together.
4. Verify all 14 digital controls, including D-pad diagonals and stick clicks.
5. Release everything; report drift/values at rest instead of applying a deadzone.
6. If possible, connect two controllers and select each slot.

## Build status

The compilation is performed locally on Windows. The supplied Linux workspace
cannot execute Windows Forms or test physical XInput devices. This release is
a buildable test package, not a precompiled or hardware-verified executable.

Repository: https://github.com/mindlux/x2m
