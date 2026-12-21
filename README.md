# Sheet Panel Yield

Compare regular-grid rectangular panel yield with or without ninety-degree rotation.

![Sample run from Sheet Panel Yield](docs/demo.webp)

## Run

Install .NET 8 SDK and runtime. Run these commands from the repository root.

```sh
dotnet build --nologo
dotnet bin/Debug/net8.0/App.dll sample.json
```

Replace `sample.json` with a JSON file following the same structure. The app prints a JSON report to standard output.

Use positive integer dimensions in consistent units and nonnegative kerf between adjacent pieces. All panels use the selected orientation.

## Verify

Run `python check.py` with Python 3.11 or newer after the build step when applicable. The check verifies the bundled scenario and confirms that an invalid input returns an error.

## Report field `unusedArea`

Sheet area outside the finished panels in square input units, including kerf.

Each JSON object must use unique field names, including nested records.
