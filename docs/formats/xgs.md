## Schema for an xgs file made with Xact 3.0 Authoring Tool, earlier versions may differ slightly and differences may be documented in the future
---

# Data Types & Endianness
All multi-byte integers (uint16, uint32) and float (32-bit IEEE 754) values are stored in the compiled platform's architecture. For example little endian on Windows and big endian on Xbox 360.

This is the format to the best of my knowledge. It may have inaccuracies.

# XGS file

| Byte Count | Type | Name | Info |
| -------- | -------- | -------- | -------- |
| 4 | char[4] | Signature | XGSF for little endian or FSGX for big endian. |
| 2    | uint16     | Content Version     | XACT SDK content version. Identifies the XACT authoring tool / SDK version that compiled the file.     |
| 2 | uint16     | Binary Schema Version     | Defines the binary schema of the file.     |
| 2    | uint16     | CRC Checksum     | A CRC-16/IBM-SDLC checksum computed over all the bytes from 0x12 to EOF     |
| 4    | uint32     | Build Time Lower 32 Bits     | The lower 32 bits of the build timestamp in Windows `FILETIME` format (100-nanosecond intervals since January 1st 1601 UTC).   |
| 4    | uint32     | Build Time Upper 32 Bits | The upper 32 bits of the build timestamp.   |
| 1    | uint8     | Flags     | Bit 0: Includes category names<br>Bit 1: Includes variable names<br>Bit 2: Big endian<br>Bits 3-7: Unused (always 0)
| 2   | uint16     | Category Count     | The number of categories.   |
| 2   | uint16     | Variable Count     | The number of variables.     |
| 2   | uint16     | Category Hash Bucket Count     | The number of hash buckets in the Category Name Hash Table<br>max(16, Category Count) entries when `Flags & 0x01` is set otherwise 0.   |
| 2   | uint16     | Variable Hash Bucket Count     |The number of hash buckets in the Variable Name Hash Table<br>max(16, Variable Count)  entries when `Flags & 0x02` is set otherwise 0.     |
| 2    | uint16     | RPC Count     | Number of Runtime Parameter Controls (RPCs).     |
| 2    | uint16     | DSP Preset Count     | Number of DSP presets.     |
| 2    | uint16     | DSP Parameter Count     | Number of DSP parameters.     |
| 4    | uint32     | Categories Offset     | Byte offset from start of file to the Category table.     |
| 4   | uint32     | Variables Offset     | Byte offset from start of file to the Variable table.     |
| 4    | uint32     | Category Hash Buckets Offset     | Byte offset to the Category Hash Buckets<br>0xFFFFFFFF if `Flags & 0x01` is not set.   |
| 4    | uint32     | Category Hash Entries Offset     | Byte offset to the Category Hash Entries<br>0xFFFFFFFF if `Flags & 0x01` is not set.     |
| 4    | uint32     | Variable Hash Buckets Offset     | Byte offset to the Variable Hash Buckets<br>0xFFFFFFFF if `Flags & 0x02` is not set.    |
| 4    | uint32     | Variable Hash Entries Offset     | Byte offset to the Variable Hash Entries<br>0xFFFFFFFF if `Flags & 0x02` is not set.     |
| 4    | uint32     | Category Names Offset     | Byte offset to the Category Name String Pool<br>0xFFFFFFFF if `Flags & 0x01` is not set.|
| 4    | uint32     | Variable Names Offset     | Byte offset to the Variable Name String Pool<br>0xFFFFFFFF if `Flags & 0x02` is not set.|
| 4    | uint32     | RPCs Offset    | Byte offset to the RPC table<br>0xFFFFFFFF if `RPC Count` is 0. |
| 4    | uint32     |  DSP Presets Offset  | Byte offset to the `DSP Preset Table`<br>0xFFFFFFFF if `DSP Preset Count` is 0.|
| 4    | uint32     |  DSP Parameters Offset  | Byte offset to the `DSP Parameter Table`<br>0xFFFFFFFF if `DSP Parameter Count` is 0. |
| 10 * Category Count    | Category[Category Count]     |  Category Table  | Array of [Categories](#category) |
| 13 * Variable Count    | Variable[Variable Count]     |  Variable Table  | Array of [Variables](#variable)  |
| Dynamic | RPC[RPC Count] | RPC Table |  Array of variable-length [RPC](#rpc) entries<br>Omitted if `RPC Count` is 0 |
| 5 * DSP Preset Count | DSPPreset[DSP Preset Count] | DSP Preset Table |  Array of [DSP Presets](#dsppreset)<br>Omitted if `DSP Preset Count` is 0  |
| 15 * DSP Parameter Count | DSPParameter[DSP Parameter Count] | DSP Parameter Table | Array of [DSP Parameters](#dspparameter)<br>Omitted if `DSP Parameter Count` is 0  |
| 2 * Category Hash Bucket Count | uint16[Category Hash Bucket Count] | Category Hash Buckets | Array of starting indices into `Category Hash Entries` (0xFFFF = empty bucket)<br>Omitted if `Flags & 0x01` is not set 
| 6 * Category Count | HashEntry[Category Count] | Category Hash Entries | Array of name lookup entries for each category<br>Omitted if `Flags & 0x01` is not set 
| Dynamic | char[] | Category Name String Pool  | Contiguous null-terminated ASCII category names<br>Contains `Category Count` strings<br>Omitted if `Flags & 0x01` is not set 
| 2 * Variable Hash Bucket Count | uint16[Variable Hash Bucket Count] | Variable Hash Buckets | Array of starting indices into `Variable Hash Entries` (0xFFFF = empty bucket)<br>Omitted if `Flags & 0x02` is not set 
| 6 * Variable Count | HashEntry[Variable Count] | Variable Hash Entries | Array of name lookup entries for each variable<br>Omitted if `Flags & 0x02` is not set 
| Dynamic | char[] | Variable Name String Pool  | Contiguous null-terminated ASCII variable names<br>Contains `Variable Count` strings<br>Omitted if `Flags & 0x02` is not set 

# Category
| Byte Count | Type | Name | Info |
| -------- | -------- | -------- | -------- |
| 1 | uint8 | Max Instances | The max number of active Sound instances assigned to the category that can play simultaneously |
| 2 | uint16 | Fade In Time | Fade-in duration (in ms) for a new sound replacing an active one when `Max Instances` is reached.<br>Only applies during instance-limit replacement; Normal playback is unaffected |
| 2 | uint16 | Fade Out Time | Fade-out duration (in ms) for an active sound being stopped and replaced by a new sound due to the categorie's `Max Instances` limit<br>Only applies during instance-limit replacement; Normal playback is unaffected |
| 1 | uint8 | Instance Limit Settings | Bits 0-2: Crossfade Type (0 = Linear, 1 = Logarithmic, 2 = Equal Power)<br>Bits 3-5: Instance Limit Behavior (0 = Fail to Play, 1 = Queue, 2 = Replace Oldest, 3 = Replace Quietest, 4 = Replace Lowest Priority)<br>Bits 6-7: Unused (Always 0) |
| 2 | uint16 | Parent Category | The index of the category's parent in the `Category Table` (0xFFFF = top-level category) |
| 1 | uint8 | Volume | The volume of the category |
| 1 | uint8 | Flags | Bit 0: Background Music<br>Bit 1: Public<br>Bit 2-7: Unused (always 0) |

# Variable
| Byte Count | Type | Name | Info |
| -------- | -------- | -------- | -------- |
| 1 | uint8 | Flags | Bit 0: Public<br>Bit 1: Read Only<br>Bit 2: Cue Instance<br>Bit 3: Reserved<br>Bit 4-7: Unused (always 0) |
| 4 | float | Initial Value | The starting value of the variable |
| 4 | float | Min Value | The lower bound for the variable |
| 4 | float | Max Value | The upper bound for the variable |

# RPC
| Byte Count | Type | Name | Info |
| -------- | -------- | -------- | -------- |
| 2 | uint16 | Variable Index | The variable this RPC modifies |
| 1 | uint8 | Point Count | Number of curve points in the RPC |
| 2 | uint16 | Target Parameter |  Target parameter:<br>0 = Volume<br>1 = Pitch<br>2 = Reverb Send<br>3 = Filter Frequency<br>4 = Filter Q-Factor<br>5+ = DSP Parameter Index (`Parameter - 5` into `DSP Parameter Table`) |
| 9 * Point Count | RPCPoint[Point Count] | Curve Points | Array of [RPCPoints](#rpcpoint) defining the curve |

# RPCPoint
| Byte Count | Type | Name | Info |
| -------- | -------- | -------- | -------- |
| 4 | float | X | Input variable value |
| 4 | float | Y | Output parameter value |
| 1 | uint8 | Curve Type | 0 = Linear<br>1 = Fast<br>2 = Slow<br>3 = Sin/Cos |

# DSPPreset
| Byte Count | Type | Name | Info |
| -------- | -------- | -------- | -------- |
| 1 | uint8 | Accessibility | 0 = Global, 1 = Local | 
| 2 | uint16 | Parameter Count | Number of parameters belonging to the preset | 
| 2 | uint16 | First Parameter Index | Index of this preset's first parameter in `DSP Parameter Table` | 

# DSPParameter
| Byte Count | Type | Name | Info |
| -------- | -------- | -------- | -------- |
| 1	| uint8 | Type | 0 = Float, 1 = Int |
| 4	| float | Value | Default parameter value |
| 4	| float | Min Value | The lower bound for this parameter |
| 4	| float | Max Value | The upper bound for this parameter |
| 2	| uint16 | DSP Preset Index | Index of the owning preset in `DSP Preset Table` |

# HashEntry

| Byte Count | Type | Name | Info |
| --- | --- | --- | --- |
| 4 | `uint32` | Name Offset | Byte offset from the start of the file to the null-terminated name in Category Name String Pool or Variable Name String Pool |
| 2 | `uint16` | Next Entry Index | Index of the next `HashEntry` in the collision chain (`0xFFFF` = end of chain) |