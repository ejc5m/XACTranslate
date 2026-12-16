using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using XACTranslate.Core.Models;

namespace XACTranslate.Core.Formats;

public static partial class XsbFormat
{
    public static void Write(SoundBank soundBank, Stream stream, GlobalSettings settings, XsbWriteOptions? options = null)
    {
        XactVersion version = options?.Version ?? soundBank.Version ?? settings.Version;
        XactPlatform platform = options?.Platform ?? soundBank.Platform ?? settings.Platform;
    }
}
