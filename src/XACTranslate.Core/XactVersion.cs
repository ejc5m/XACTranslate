using System;
using System.Collections.Generic;
using System.Text;

namespace XACTranslate.Core;

public readonly record struct XactVersion(
    string Name,
    ushort ContentVersion,
    ushort XgsFormatVersion,
    ushort XsbFormatVersion,
    uint XwbFormatVersion,
    int XapProjectVersion)
{
    public static readonly XactVersion Xact3_7 { get; } = new("XACT 3.7 (XNA 4.0)", ContentVersion: 46, XgsFormatVersion: 42, XsbFormatVersion: 43, XwbFormatVersion: 44, XapProjectVersion: 18);

    public override string ToString() => $"{Name} (Content v{ContentVersion})";
}