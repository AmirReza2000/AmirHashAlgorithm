# AmirHashAlgorithm

A simple WPF utility for generating SHA-256 hashes with an optional salt.

## Features
- Input validation with clear feedback and disabled hashing button until valid text is entered.
- Optional salt appended to the input before hashing for deterministic but configurable output.
- Hash output displayed in a resizable window using hexadecimal encoding for easier interoperability.
- One-click copy with a non-blocking confirmation message.

## Getting started
1. **Restore and build**
   ```bash
   dotnet restore
   dotnet build
   ```

2. **Run the app**
   ```bash
   dotnet run --project AmirHashAlgorithm/AmirHashAlgorithm.csproj
   ```

## Usage notes
- Enter the text to hash and (optionally) a salt. The salt is appended directly to the input before hashing.
- The hash is produced as a hexadecimal string. Copy it from the result window or simply close the window when finished.
- Errors during hashing are surfaced in the main window status area for easier troubleshooting.

## Testing
Unit tests cover hashing behavior with and without salt and validate error handling:
```bash
 dotnet test
```
