# AuroraLib.Core

AuroraLib.Core is a high-performance utility library for binary data processing, providing efficient tools for stream handling, memory management, binary structures, and low-level data manipulation.
It supports multiple .NET versions, including older frameworks, by providing compatibility implementations and extensions that bridge API gaps between different runtime versions.

[![NuGet](https://img.shields.io/nuget/v/AuroraLib.Core.svg?style=flat-square&logo=nuget)](https://www.nuget.org/packages/AuroraLib.Core)

## Features

### Compatibility

| Utility              | Description                                                                  |
|----------------------|------------------------------------------------------------------------------|
| `BitOperations`      |Provides bit manipulation operations for older .NET versions.                 |
| `CollectionsMarshal` |Provides access to the underlying storage of collections on older .NET versions.|
| `StreamExtension`    |Backports modern stream operations such as ReadExactly and ReadAtLeast.       |
| `MemoryExtensions`   |Provides compatibility implementations for modern span and memory APIs.       |
| `CollectionExtension`|Provides extension methods for collections, lists, and dictionaries.          |
| `EncodingExtension` | Provides span-based encoding and decoding operations for older .NET versions. |
| `ZLibStream`         |Provides zlib compression and decompression support for older .NET versions.  |

### Stream Utilities

| Utility              | Description                                                                  |
|----------------------|------------------------------------------------------------------------------|
| `StreamExtension`    | Provides extensive stream utilities for reading, writing, and more.          |
| `MemoryPoolStream`   | Memory-efficient stream implementation that uses ArrayPool to reduce allocations. |
| `SubStream`          | Provides access to a specified portion of an underlying stream.              |
| `BitReader`          | Methods for reading bit streams with fine-grained control.                   |
| `BitWriter`          | Methods for writing bit streams efficiently.                                 |
| `PathX`              | Performs operations on spans that contain path information.                  |

### Collections

| Utility               | Description                                                                |
|-----------------------|----------------------------------------------------------------------------|
| `PoolList`            | A memory-efficient list implementation that utilizes a pooled.             |
| `ObservableDictionary`| A dictionary that raises notifications when items are changed.             |

### Value Types

| Type                | Description                                                                  |
|---------------------|------------------------------------------------------------------------------|
| `Int24`             | A 24-bit signed integer.                                                     |
| `UInt24`            | A 24-bit unsigned integer.                                                   |

[Benchmarks](https://github.com/Venomalia/AuroraLib.Core/blob/main/Benchmarks.md)

## AuroraLib Ecosystem

AuroraLib.Core provides the shared foundation for most libraries in the AuroraLib ecosystem.

Related projects include:
- **[AuroraLib.Core.Format](https://github.com/Venomalia/AuroraLib.Core.Format)** – Format definitions, metadata, and format recognition.
- **[AuroraLib.Compression](https://github.com/Venomalia/AuroraLib.Compression)** – Compression and decompression algorithms for various formats.
- **[AuroraLib.Pixel](https://github.com/Venomalia/AuroraLib.Pixel)** – Pixel and image processing abstractions.
- **[AuroraLib.Pixel.Formats](https://github.com/Venomalia/AuroraLib.Pixel.Formats)** – Support for common image formats.
- **[AuroraLib.Pixel.Formats.Dolphin](https://github.com/Venomalia/AuroraLib.Pixel.Formats)** – Texture formats used by Nintendo GameCube and Wii games.