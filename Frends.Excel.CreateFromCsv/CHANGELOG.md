# Changelog

## [2.0.0] - 2026-12-11

### Changed

- [Breaking] Replaced the single-sheet CSV inputs with a `Sheets` array.
  - To upgrade, move the existing `SourcePath`, `SheetName`, and `Delimiter` values into the first `Sheets` entry. Add more entries to create additional worksheets.

## [1.2.0] - 2026-07-17

### Changed

- Updated copyright information to comply with Frends platform standards

## [1.1.0] - 2026-02-23

### Fixed

- Ensure FrendsTaskMetadata.json is included in NuGet package

## [1.0.0] - 2026-02-09

### Added

- Initial implementation
