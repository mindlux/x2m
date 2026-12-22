# X2M — Xbox to MIDI

**v0.4.22 · Pre-release · Windows 10/11**

X2M is an advanced Xbox-to-MIDI mapping program I built to replace my personal GlovePIE setup. It transforms an Xbox controller into a configurable MIDI performance controller for live visuals, music and other MIDI-capable software.

Originally developed for my visual performance setup in Magic Music Visuals, X2M brings together real-time controller input, custom MIDI assignments, beat-synchronised behaviour and animated transitions in a dedicated graphical interface.

## A note about this pre-release

The v0.4.16 build is working with my existing visual software and is my confirmed development baseline. This update adds named presets and individually assignable analogue MIDI destinations while retaining selectable signed stick output, the rescaled circular dead zones, adaptive tap tempo, four-beat display and phase reset. It still contains some legacy behaviour from my original GlovePIE script: certain buttons send two MIDI controls, with the second used to manage transitions in my visual software.

These are known limitations of the current pre-release. I intend to remove the personal dual-control mappings before a general public release and replace them with cleaner, standard configurable mappings. For now, they remain in place for my own PerZonal reasons.

## Features

- **DirectX XInput:** real-time Xbox controller input, with monitoring of up to four controller slots.
- **MIDI routing:** manual selection of an existing Windows MIDI output, including virtual ports created with loopMIDI.
- **Custom button mapping:** assign MIDI message types, channels, control or note numbers and output ranges to individual digital controls on Controller 1.
- **Button behaviours:** Hold, Toggle, Cycle (CC), Random and BPM-synchronised automatic presses.
- **Transitions:** selectable graphical curves (ON/OFF, triangle, saw up, saw down, sine and square) with adjustable duration for supported message types.
- **Master BPM:** mouse or spacebar tap tempo, manual tempo entry (10–300 BPM), four-beat graphical playhead with phase reset and subdivisions from 16 bars down to ⅛ bar.
- **Analogue controls:** X/Y inputs for both thumbsticks and independent LT/RT trigger inputs; adjustable circular thumbstick dead zones. Both axes stay at the selected centre value inside the zone; remaining travel is rescaled through the complete 0–127 range, with the first non-neutral step immediately outside the boundary. The raw readouts are unmodified.
- **Live controller interface:** moving thumbsticks, immediate legacy press feedback and actual MIDI-driven illumination for custom mappings.
- **Diagnostics:** direct raw XInput values, last transmitted MIDI message and a successful MIDI output packet counter.
- **Presets:** named, independent presets with import, duplicate/new, blank reset and save/export; every button and axis is stored explicitly, including disabled assignments.

### Supported custom MIDI messages

Control Change (CC), Note On/Off, Program Change, Pitch Bend, Channel Pressure and Polyphonic Aftertouch. Analogue inputs on the first two controller slots support individual CC assignments; the original preset retains the default destinations.

## Getting started

1. Extract the source archive on Windows 10 or 11.
2. Close GlovePIE and any older X2M instances.
3. Run `Build-and-Run.cmd` to compile and launch X2M. The script uses the Windows .NET Framework C# compiler.
4. Connect an Xbox controller and select the desired existing MIDI output. MIDI output starts disabled.
5. Click a digital button on the controller graphic to customize its mapping. Enable **Use custom MIDI mapping** and save your settings. Click either thumbstick to adjust its dead zone or choose its MIDI range. The range applies to both axes on that stick, independently of the stick-click button mapping. Standard centre 64 remains the default. Signed CC uses a centre of 0, positive values 1–63 and negative values −64 to −1 encoded as 64–127 (two’s complement). The same circular dead-zone rescaling applies to both ranges: signed mode holds 0 throughout the dead zone, sends +1/−1 at departure, and uses all remaining physical travel. The receiving application must decode values ≥64 as value − 128. The original CC numbers are unchanged in PerZon Visuals. Click a raw axis value or LT/RT to change its MIDI channel/CC or disable it.
6. For BPM behaviour, set or tap the master tempo, then press the mapped physical button to arm or disarm its repeating output. The playhead loops over four beats (two seconds at 120 BPM). Press **RESET** or Backspace to restart the master beat grid at zero without changing the BPM. Armed BPM mappings remain armed and play on the restarted downbeat. Backspace remains available for text editing when the BPM input is focused. Tap sessions close after two seconds at ordinary tempos, but wait for 1.5 times the slower recent or averaged beat interval at low tempos (up to nine seconds). A first tap has a nine-second acquisition window so even 10 BPM can be detected from a faster starting tempo.

To test the interface without controller hardware, run `Build-and-Run.cmd --demo`. To run the built-in regression checks, use `Build-and-Run.cmd --self-test`.

### Presets
- On first run, your existing button mappings transfer into **PerZon Visuals**. The original profile file stays untouched.
- Select a named preset beside the BPM playhead. **New** asks for a name and whether to reset all mappings. Leave reset unchecked to duplicate current settings, or check it for a blank preset with all 14 digital controls and 12 routed analogue axes disabled. The blank preset starts at 120 BPM.
- Assign disabled digital inputs using **Use custom MIDI mapping**; assign axes by clicking the raw value or trigger graphic and enabling MIDI CC. Disabled entries are always stored.
- Click the save icon to save the current preset and tempo. Mapping edits save automatically, and switching saves the departing preset. Right-click the save icon to export a portable XML preset; use **Import** to add it independently.
- Switching clears old output states (including active notes, transitions and BPM arming), applies the new preset and restarts the beat phase. Old routes may send a final release/neutral message before switching. The MIDI port stays selected, and a blank preset sends no new MIDI.
- Presets and active selection are stored in `%LOCALAPPDATA%\X2M\Presets`. Back up that folder, or export presets individually. The included `X2M.PIE` is the original reference script; GlovePIE is not required to run X2M.

## Development status

This is a source prebuild, not the finished public release. The v0.4.16 baseline has been confirmed with my own controller and Magic Music Visuals setup; this update still needs Windows testing. Broader hardware and software compatibility remains to be tested.

Future development includes standardising the remaining legacy mappings, in-app virtual MIDI device creation, extended trigger mapping and microphone-based tempo detection. These are not yet implemented.

See [CHANGELOG.md](CHANGELOG.md) for the development history.
