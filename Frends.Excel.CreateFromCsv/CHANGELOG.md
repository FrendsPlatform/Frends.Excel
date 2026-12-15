# Changelog

## [2.1.0] - 2026-12-15

### Fixed
- Downgraded CsvHelper from 34.1.0 to 33.1.0 due to maintain compatibility with other tasks.

## [2.0.0] - 2026-12-11

### Changed

- **[Breaking Change]** Replaced the single-sheet CSV inputs with a `Sheets` array. To upgrade, move `SourcePath`, `SheetName`, and `Delimiter` into `Input.Sheets[0]`; keep `DestinationFileName` and `DestinationDirectory` at the top level. The packaged migration does not move these values automatically, so update the Process inputs manually.
- **[Breaking Change]**  Original exceptions can be now rethrown instead of being wrapped in a generic exception. This allows for more detailed error handling and debugging.
- **[Breaking Change]** Cancellation now throws `OperationCanceledException` before `ThrowErrorOnFailure` is checked to respect Frends cancellation token.
- Add .net10 support.
- Updated CsvHelper (33.1.0 → 34.1.0) and other NuGet package dependencies to the latest versions.

## [1.2.0] - 2026-07-17

### Changed

- Updated copyright information to comply with Frends platform standards

## [1.1.0] - 2026-02-23

### Fixed

- Ensure FrendsTaskMetadata.json is included in NuGet package

## [1.0.0] - 2026-02-09

### Added

- Initial implementation
