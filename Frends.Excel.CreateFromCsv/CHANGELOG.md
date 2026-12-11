# Changelog

## [2.0.0] - 2026-12-11

### Changed

- **[Breaking Change]** Replaced the single-sheet CSV inputs with a `Sheets` array. To migrate from the previous version you need to manually create a `Sheets` array with a single element containing the previous CSV input data.
- **[Breaking Change]**  Original exceptions can be now rethrown instead of being wrapped in a generic exception. This allows for more detailed error handling and debugging.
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
