# Workbench delivery evidence

The [fixed checklist](../Runtime/Workbench/DataWorkbenchPlan.md) covers the original November delivery. The checks below distinguish later regression testing from that demonstration.

## Editor and Windows cache regression checks — 2026-12-27

Unity 6000.7.0f1 on Windows ran the full `com.fuzzphyte.utility.analytics.workbench.tests` assembly in batch Edit Mode twice. Both processes exited with code 0. Each run included the explicit 487,006-row recovered CSV test.

| Temporary directory | Passed | Failed | Skipped | Inconclusive | NUnit duration |
| --- | ---: | ---: | ---: | ---: | ---: |
| Normal Windows user TEMP | 198 | 0 | 0 | 0 | 66.23 s |
| Extended TEMP and TMP, 79 characters | 198 | 0 | 0 | 0 | 63.92 s |

These runs covered Editor windows through automated tests. The manual graph-gallery walkthrough, Play Mode and standalone package installation were outside this check.

The original drag test expected a staged edit. The current Editor applies a valid source or calculated column drop immediately. The revised test verifies an actual series build, X fit, rejection of foreign or mismatched identifiers, Undo/Redo and calculated-column reordering. The projection test now compares the active binding immediately before and after revealing a row, then verifies the saved Y column after reopening. Its previous snapshot predated the plotted series.

The Windows run originally failed to open generated files with paths of 260–264 characters. Workbench now budgets for payloads, staging directories and the temporary ownership manifest. Compact series metadata stores the full key. Spatial and alignment metadata already verify their full keys. The original series format remains in use for short paths.

The deep-root fixture builds and reopens series, spatial points, alignment, aligned values and nested plots under a 140-character managed root. It verifies all generated file paths stay below 260 characters on Windows, evicts the entry and checks the original CSV. A second fixture substitutes a different complete series for the same dataset and checks that identity verification rejects it. It also exercises refusal before publication when even the compact path or temporary manifest cannot fit. The managed-window fixture checks cleanup after detached plots separately from the later cancelled import.

The following sections preserve the earlier delivery and UI checks. Their references to windows left open and local machine state apply to those sessions.

## Sheet row-range verification

The sheet Row Range controls follow the correction/resource section. Inclusive first/last values match table row numbers; the table retains all source rows, dims exclusions, marks boundaries and supplies one-row boundary nudges and jump controls. Sheet-created scalar/detached, histogram, overlay, scatter and 3D figures inherit the span. Open panels update in place, preserving their dockable window identities, camera and appearance. Saved sheet spans and figure links/snapshots round-trip through workbook metadata and image provenance. Previously unlinked same-source figures adopt the sheet on first Apply; workbook-level aligned comparisons retain their alignment-recipe scope.

Final connected verification: clean Unity compilation and **63 passed / 0 failed / 0 skipped / 0 inconclusive across 17 related fixtures**. The new runtime fixtures cover excluded invalid/outlier rows, equal-X boundary neighbors, pyramid summaries, single rows, source-row identity, independent cache keys, histogram counts, bounded point sampling, legacy defaults, invalid spans and UTC midnight/microsecond origins. The connected Editor fixture verifies every sheet figure family, independent views of one source, live in-place updates, Undo/Redo, legacy figure adoption, workbook save/open, boundary nudging and reset.

Real recording acceptance used inclusive table rows **400001–401000**: **1,000** scoped scalar records, source start index **400000**, elapsed X **0–2.4975 s** from UTC ticks **638727123920000000**, and **1,000 valid / 0 invalid** 3D source rows. Table exclusions and the start boundary were inspected in the Editor. The previous full-row setting (**487,006 rows**), table position and original X viewport (**777.58698852547–1272.5906313803964**) were restored. The source SHA-256 remains `0fdd196c7386457c1184198504fea7287c925416aa658ba4a494cfb4e670dc44`; no workbook or existing gallery export was overwritten. Temporary detailed evidence is in `%LOCALAPPDATA%/Temp/workbench-rowrange-final-tests-20261112.json`, `workbench-real-row-range-observation.json` and `workbench-real-row-range-restored.json`. Unity generated the new source/test metadata; no packages or Unity-generated files were manually authored. `git diff --check` passed.

## Point inspection, unit presets and top-panel foldouts

Embedded plot clicks select actual cached source extrema/endpoints, mark the sample and navigate to its original source row. Table navigation prioritizes Y, retaining the normal column layout; only graph-axis cells are boxed (including UTC date/time when visible), and row-domain X can box the intrinsic row-number cell. Clear point removes the transient link. Work uses bounded background admission/cache leases and discards responses if the active sheet, series, view or axis settings change. Linear/log/inverted mappings, large X origins, equal-X ties, envelopes, misses, cancellation, exact source identity, UTC axis-cell linkage and Y navigation have focused regression coverage.

Source units now provide preset symbols, optional custom text behind Custom override, header-label hints and a separate Applied units readout. Celsius in a CSV column header is not a numeric type or an automatic declaration; the real recording's temperature column remains unspecified until Apply. Header suggestions do not mutate measurements or metadata, every preset parses in the existing unit engine, and custom symbolic units remain supported. Active sheet and Row Range are independently collapsible with serialized window state; lower graph parameter sections were left unchanged after the user's hold request.

Following the Editor crash/restart, JohnTest was opened directly through the existing workbook handler to bypass the automated-mode file dialog. All three sheets admitted successfully, preserving the saved inclusive range **310000–487006**. Both collapsed regions were visually inspected in the live Editor. Compilation is clean; **15 focused tests passed** (2 cache-picking, 1 connected plot/table-picking, 3 source-unit/typed-declaration, 9 Workbench window tests), with no failed/skipped/inconclusive tests in those completed runs. New picking tests use frame-driven UnityTest wrappers to keep asynchronous verification responsive. The earlier interrupted run is not counted as passing evidence. No lower graph UI redesign, data conversion, new dependency or manual Unity-generated metadata was introduced.

## Table cell grid

Active sheet includes Cell grid and a conditional Grid opacity slider (0–1, default 0.35). Thin, DPI-aware lines use the existing table/header separator RGB palette and draw only during repaint; raw and calculated/projected tables share the same grid path. Settings belong to individual sheet views and round-trip in workbook metadata; old workbooks default to grid off and invalid opacity values are rejected. Cell-grid drawing does not touch source values, row filtering or plot/cache requests.

Connected verification: clean compilation and **10/10 focused tests passed** (new per-sheet grid save/open, legacy defaults and opacity-validation integration fixture plus nine Workbench window regressions). Two views sharing one source retain independent grid settings, and loading leaves saved workbook bytes unchanged. Lower graph parameter sections were not changed.

## Completed delivery verification

- Unity 6000.6.7f1, project `C:\GItHub\FPLibraries\FPLibraries`; connected Editor Pipeline 0.10.0-exp.1 and CLI 1.0.0-beta.17.
- Compilation: connected `unity recompile` reported up to date with zero errors/warnings after import of the current source. Initial refresh requests occasionally returned HTTP 400 across domain reload; the subsequent request completed successfully.
- Edit Mode assembly `com.fuzzphyte.utility.analytics.workbench.tests`: **170 passed, 0 failed, 0 skipped, 0 inconclusive**, 35.83 seconds, observed 2026-11-12 after the annotated 3D export change. The focused 3D render/export/picking/resource-cleanup fixture also passed, including large-origin source bounds and visible labels.
- Runtime additional-artifact reservations: new files extend ownership only after validating old content, exact declared new paths, bounds and quota. Unexpected/modified content remains protected. Pending commits retain their reservation/pin through cancellation even when the caller disposes the lease.
- Runtime managed source import/recovery: source leases pin caches across shared readers; unused caches evict; an absent index reconstructs with the original dataset/import identity and supports page reads. Changed-original refusal leaves saved source metadata untouched and releases the failed candidate's pin.
- Managed series/spatial/alignment/aligned-value products, including derived indexes and subsequent plots, have passed a combined ownership/eviction test: all generated files evicted together without becoming accidental protected content. Cache reads retain worker pins; shared scalar sessions retain a pin until their final view closes.
- Managed workbook recovery has passed a test restoring two sheet views, widths, a correction, a calculated column and an aligned-scatter recipe after eviction; rebuilding the recipe succeeds. The saved workbook bytes remain unchanged. Failed admission of a later missing source releases earlier recovery pins.
- Local JSON settings round-trip and reject roots inside Assets, drive roots and invalid quotas. The default is 4 GiB.
- Normal Editor paths now use managed imports, registered-source/cache verification, workbook recovery and settings controls. An isolated managed-store Editor integration test passed: normal Add CSV creates two views sharing one cache; a correction, calculation, layout width and saved histogram survive Save/Open Workbook after eligible eviction; saved workbook bytes and original measurements remain unchanged.
- That test verified detached histogram, scalar, overlay, scatter and 3D ownership after the table closes, releasing only after the last view/worker finishes. Settings changes refuse while views are live without disabling subsequent imports. Changed-original admission preserves a separate sentinel workbook. Immediate close during import releases reservations and leaves generated payload safely trimmable.
- Atomic import/product publication now finishes ownership registration if cancellation arrives just after publication, then observes cancellation. Failed ownership publication still protects unexpected/modified content.
- Live real-file intake was triggered with the UI Add sheet button; the unverified prefix was observed before indexing completed. Current intake confirms 487,006 rows and 34 columns, Windows-1252. Source SHA-256 was rechecked after all demonstration actions and remains unchanged.
- Distant row navigation, column resizing/hiding, separate sheet layouts, a correction with Undo/Redo and reversion, and a supported calculated column were demonstrated in the active Editor. Three sheet views and three saved figure recipes are in the gallery workbook; two scalar plots are saved with their sheet bindings. A separate workbook preserves the correction demonstration; the gallery has zero active cell overrides.
- A before-reload marker confirmed actual script reload with open managed real-file views. Both views reverified afterward, with no cache-lock error. Subsequent code reloads also restored the active tables and detached plots.
- Five 1920×1080 PNG/provenance folders have been generated and visually inspected. The 3D exporter was extended to include axis labels/units and viewport/count disclosure; its gallery view displays 24,000 of 476,446 matching rows inside an explicit ±15 m/s² XYZ viewport. Picking/revealing a real point matched the original CSV doubles exactly. This is sensor space, not an animal trajectory.
- Unity generated metadata for the new runtime service and test source through normal import.

## Local demonstration artifacts

Run folder: `C:\GItHub\FPLibraries\BioLoggingData\Workbench_Delivery\Delivery-20261112-032907` (outside Assets/package).

`Gallery.md` links `Gallery.fpworkbook`, `CorrectionDemo.fpworkbook` and all five `.fpfigure` images/provenance records. Observation JSON files capture source identity, correction/Undo/Redo/reversion, actual reload, point inspection, hardware, timings and OS memory samples. These generated/private demonstration artifacts are not package assets and must not be committed to the Analytics repository.

Real-file observations on an Intel Core Ultra 9 275HX / 68.1 GB OS-visible RAM / Samsung PM9E1 NVMe / Unity 6000.6.7f1: initial preview about 9.5 ms; indexed table 5.489 s; depth plot 5.944 s; cached zoom 0.166 s; histogram 15.313 s while overlay activity was also running; three-series overlay 28.338 s; 3D build/preparation/export 7.160 s. OS cache state was unknown. Whole-process working set/private bytes were sampled separately from Workbench's estimated buffer reservations; in-Editor Mono memory counters returned zero and were discarded. Only a post-export sample exists for 3D, so no 3D memory peak is claimed. See the local gallery for exact evidence and limits.

## Final isolated-store acceptance and audit

The full recovered recording was imported through normal Add CSV into a dedicated temporary managed root under the run folder, taking 5.648 s. Closing its view allowed deliberate eligible eviction. Opening `Acceptance-Gallery.fpworkbook` through the actual Editor workbook handler reconstructed a new cache in **5.432 s**, verified the exact source/import identity, and restored all three sheets, source units, calculated column, layout and three saved figure recipes. The saved workbook bytes remained unchanged; the recovered in-memory references alone changed. The restored workbook and regenerated plots were inspected in Unity.

Both scalar bindings plus the saved histogram, overlay and 3D recipes regenerated successfully from the newly reconstructed cache. All five were ready after **31.693 s**, including shared background admission/queuing: histogram at 13.060 s, 3D at 20.024 s, overview at 25.919 s, overlay at 31.600 s and detail at 31.693 s. These overlapping times are elapsed since the combined request, not individual isolated benchmarks. Cached 25-row, nine-column source reads at rows 0, 400000, 486900 and 400000 took **0.768, 0.556, 1.193 and 2.153 ms** respectively; they measure the page API, not full UI repaint latency.

An external 12-sample, two-second OS observation window during/after this acceptance recorded maxima of **3,845,292,032 bytes working set / 4,878,835,712 private bytes**. It does not cover the entire recovery/regeneration interval and is not an operation peak. In-Editor counters again returned zero and are explicitly unavailable.

After every view/worker closed, a second trim reclaimed the recovered entry and **82,889,932 bytes**, including all generated plot artifacts, leaving zero managed payload. All **15 workbook/export files** checked before/after were byte-identical. The normal root/quota was restored from its saved settings. The original gallery then reopened from its normal cache in **816.886 ms**, with three sheets and no error, and remains open for handoff. Evidence: `AcceptanceImport.json`, `AcceptanceEviction.json`, `AcceptanceRecovery.json`, `AcceptanceRestoredSnapshot.json`, `AcceptanceNavigation.json`, `AcceptanceRegeneration.json`, `AcceptanceMemorySamples.json`, `AcceptanceFinalTrim.json` and `AcceptanceCachedReopen.json` in the run folder. The small-fixture tests additionally prove restored corrections and aligned-recipe regeneration, changed/missing-source refusal, protected content, failed publication and shared-window lifecycle cases.

The final artifact audit confirmed exactly five 1920×1080 PNG/provenance folders, with every PNG SHA-256 matching its provenance, and reread the unchanged original source hash. `Gallery.fpworkbook` has three sheets, three figure recipes, one calculated column and zero active cell overrides; `CorrectionDemo.fpworkbook` separately preserves the demonstration correction. See `FinalArtifactAudit.json` and `Gallery.md` in the run folder.

Final connected compilation reported up to date, zero errors and zero warnings; the completed connected test status confirms **170/170 passed in 35.83 s**, with no failed/skipped/inconclusive tests. `git diff --check` passed. Runtime C# has no UnityEditor references; no dependency/package changes or manually authored Unity-generated artifacts were introduced. Existing user changes and archived documentation were preserved. Private recordings, the gallery and generated acceptance products remain outside the package.

The fixed checklist is complete. Deferred scientific equivalence, Biologging integration, advanced spreadsheet features, Entities/Burst redesign and additional platform qualification remain outside this delivery. Process-memory and timing observations apply only to this Editor run; displayed plot summaries/sampled points are not replacement measurements.

## Divider follow-up — 2026-11-12

Corrected the embedded graph divider: drag size is relative to the initial grab position, instead of a fixed window-bottom offset. Divider control IDs are allocated before variable table/sidebar controls, and captured drags are consumed before table/plot input. This prevents initial shrink/jump and capture loss as the table changes height. The user confirmed the live fix. Connected compilation is clean; the focused `FPWorkbenchWindowTests` fixture passed **8/8**, including repeated upward/downward drags across repaints, a second grab and unchanged loaded-page identity. This verifies that vertical resizing reuses the table page; no general redraw-performance claim is made.

## 3D display follow-up — 2026-11-12

Added independent live source-origin and X/Y/Z bounds-frame toggles, plus a yellow ring over the selected prepared point. Origin is source `(0,0,0)`, not the local presentation center; it is hidden outside displayed bounds. These display controls do not rebuild point data. Visibility and the new near clip setting round-trip in figure metadata and annotated exports respect visibility; the transient selection ring stays in the live viewer. Near clip defaults to `0.001` normalized preview units, adjustable from `0.00001` to `1`; the actual open camera was inspected at `0.001`. Far depth accommodates camera pan. Bounds-frame lines now clip against depth and viewport edges rather than disappearing when an endpoint is offscreen.

Connected compilation passed with no errors/warnings. The 3D fixture passed **2/2**, covering rendered points, selection projection with a 1e12 source origin, false-origin suppression, visibility/near metadata restoration, export/resource cleanup, and line segments crossing viewport/near planes. Related figure/session tests passed **2/2** and saved-figure workbook/reopen tests **1/1** (five focused tests, no failures/skips/inconclusive results). The pre-existing gallery workbook also validated with the new near-clip default, without rewriting it. `git diff --check` passed; no dependencies or generated files were authored.

## Axis values follow-up — 2026-11-12

Added the Axis values display toggle, saved in 3D figure settings. Visible bounds-frame axes show up to five source-coordinate ticks with declared units at the high end; projected label overlap is suppressed. Annotated PNG exports respect the same toggle. Connected compilation is clean and the 3D fixture passed 2/2 tests, including distinct labels across a narrow range at source offset 1e12, normalized tick placement, hidden-value metadata restoration and export with numeric labels enabled. No data rebuild or dependency change is involved; git diff --check passed.

### Overview plot styles

Fixed style-independent aggregated overview rendering in live scalar/overlay plots and PNG export. Points uses sized summary-extrema markers; Line/Step add clean-bin endpoint traces alongside extrema envelopes. Labels disclose summary geometry. Unity compilation reported no errors/warnings; all 3 FPWorkbenchFigureTests passed, including distinct aggregated style geometry, marker size, log/gap handling and shared session/export checks.

### Dockable scalar Plot Settings

Consolidated sheet/scalar-figure binding, presets, labels/axis scales, range/inversion, style and grid/Y limits into one dockable Plot Settings panel. It follows the focused sheet or scalar Figure Window, displays its target and owns no session/worker lease. Active sheet controls stay in the Workbench sidebar. Figure Windows now emphasize the graph, with compact Fit X/settings/export actions and click inspection (ring, row/Y, clear and Y-prioritized source-row reveal). Image-export controls are reached through the same panel. Detached figures remain editable after a sheet closes.

Unity 6000.6.7f1: final compilation/console ground truth reports no compilation failure or current errors/warnings. All **33 focused tests passed**: PlotSettingsWindow 2 (shared identity, Undo, actual workbook save/load, serialized target restore, lease/close lifetime, standalone rebinding/Undo and native-window point click), Figure 3, Window 9, Document 18, and PlotPickingWindow 1. Inspected the new panel and compact Figure Window on JohnTest's depth sheet; confirmed exactly one panel, docked it using Unity's supported window API, verified dock state after layout, and returned it to a floating window. Original workbook metadata was not saved over during this UI verification. The original DataWorkbenchPlan.md was not extended.
