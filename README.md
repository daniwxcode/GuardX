# GuardX

[![Build](https://github.com/daniwxcode/GuardX/actions/workflows/build-and-publish.yml/badge.svg?branch=main)](https://github.com/daniwxcode/GuardX/actions/workflows/build-and-publish.yml)
[![Coverage](https://codecov.io/gh/daniwxcode/GuardX/branch/main/graph/badge.svg)](https://codecov.io/gh/daniwxcode/GuardX)
[![NuGet](https://img.shields.io/nuget/v/GuardX.svg)](https://www.nuget.org/packages/GuardX)
[![License: MIT](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)

A lightweight, fast, and analyzers-backed guard/validation library for .NET8.0, with ASP.NET Core extensions and Roslyn analyzers.

## Install

```powershell
dotnet add package GuardX
```

## Quick start

```csharp
using GuardX;

Guard.Against.Null(arg, nameof(arg));
Guard.Against.NullOrWhiteSpace(name);
Guard.Against.OutOfRange(value,1,10);
```

### ASP.NET Core

```csharp
// Example placeholder - package `GuardX.AspNetCore`
services.AddGuardX();
```

## Analyzer package

Enable additional diagnostics by referencing `GuardX.Analyzers` as an analyzer in your project.

```xml
<ItemGroup>
 <PackageReference Include="GuardX.Analyzers" Version="[latest]" PrivateAssets="all" />
</ItemGroup>
```

## Contributing

- Fork the repo and create a feature branch from `dev`
- Run `dotnet test` and ensure coverage stays healthy
- Submit a PR to `dev`. We use GitHub Actions for CI and Codecov for coverage

## Release

- Create a tag `vX.Y.Z` on `main` and push it. CI will pack `src/GuardX` and publish to NuGet.org

## Maintainer

Daniel WOAGOU ([@daniwxcode](https://github.com/daniwxcode))
