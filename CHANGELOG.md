# X2M — Changelog

A concise record of major development milestones and working pre-release features.

## v0.4.22 — Named presets
- Preset selector, import, new and save controls beside the BPM timeline; portable XML export via the save icon.
- Existing settings migrate into PerZon Visuals, with original mapping file preserved.
- New presets can duplicate current settings or explicitly disable every digital and analogue MIDI assignment.
- Individual analogue CC editors plus independent saved mapping data, tempo and dead-zone settings.
- Preset switching releases old output states and clears automation state before activating the next mapping.
- Added blank-preset, deep-copy, round-trip, import and active-selection regression checks.

## v0.4.21 — Selectable stick MIDI range

- Added independent standard centre-64 and zero-centred signed CC modes to the left and right stick editors.
- Signed mode encodes −64…+63 in standard MIDI CC bytes (two's complement).
- Saved range settings persist independently of digital stick-click mappings; existing profiles retain centre-64 defaults.
- Dead-zone rescaling and original CC assignments are unchanged.

## v0.4.20 — Continuous dead-zone output

- Both stick axes remain at MIDI 64 within the circular dead zone.
- Remaining travel is directly rescaled to the MIDI output range, without an intermediate stick-value conversion.
- The first non-neutral step starts immediately beyond the zone, maintaining full-range output and normal idle stability.
- Added regression tests for both sticks, controller slots, diagonal motion and high dead-zone settings.

## v0.4.19 — Adaptive slow-tempo tapping

- Adaptive tap timeout preserves the familiar two-second minimum and allows slower tempos to be measured.
- Extended first-tap acquisition window so slow rhythms can be detected from any starting BPM.
- Expanded the master BPM range to 10–300, including matching BPM pulse timing.

## v0.4.18 — Four-beat display and phase reset

- Corrected the timeline to four actual beats (one bar), looping every two seconds at 120 BPM.
- Added RESET and Backspace shortcuts to reset master beat phase to zero without changing BPM.
- Preserved the armed state of BPM mappings and restarted them on the resynchronised grid.

## v0.4.17 — Graphical tempo display

- Replaced the running beat number with a four-bar (16-beat) timeline.
- Added a moving neon-green playhead, bar numbers 1–4 and beat subdivision ticks.
- Retained the verified v0.4.16 MIDI and BPM processing without modification.

## v0.4.16 — Working pre-release baseline

- Verified by the author with the original Magic Music Visuals setup.
- Separated direct physical button highlights from legacy MIDI counters and transition fades.
- Custom mappings continue to display their actual transmitted MIDI output.
- Preserved compatibility with the original GlovePIE mappings while keeping the controller responsive.
- Established this version as the known-good baseline for future development.

Documentation refreshed without any code or MIDI mapping changes.

## v0.4.10–v0.4.15 — Interface and output monitoring

- Refined the matte-charcoal controller and foreground thumbstick rendering.
- Restored the working main interface and manual MIDI output selector.
- Added compact raw analogue value readouts and a true MIDI output packet counter.
- Improved analogue MIDI stability and legacy ABXY/D-pad highlight handling.

## v0.4.7–v0.4.9 — Analogue control and expanded BPM options

- Added independent circular thumbstick dead zones with graphical adjustment and transparent overlays.
- Improved the controller visual design.
- Added fractional-bar BPM trigger subdivisions.

## v0.4.4–v0.4.6 — MIDI feedback and beat control

- Added button brightness feedback based on transmitted MIDI values.
- Introduced BPM-based automatic presses and musical time divisions.
- Added physical arming/disarming of BPM mappings and isolated master tap tempo from controller buttons.

## v0.4.0–v0.4.3 — Custom mapping and transitions

- Introduced per-button MIDI mapping, configurable behaviour and transition curves.
- Added master BPM, tap tempo, random values and more responsive timing.
- Preserved existing GlovePIE assignments for uncustomized controls.

## v0.3.0–v0.3.2 — MIDI compatibility and routing

- Ported the original GlovePIE mappings.
- Evaluated MIDI output routing and adopted a single manual output selector for testing.

## v0.2.0 — MIDI output evaluation

- Introduced early MIDI transmission and virtual MIDI workflow experiments.

## v0.1.0 — First XInput test

- Established real-time Xbox controller input using DirectX XInput.

## Before public release

- Replace personal dual-CC and legacy transition-control behaviour with standard configurable defaults.
- Continue compatibility and performance testing.
- Explore in-app virtual MIDI device creation, extended analogue trigger mappings and microphone-based tempo detection.
