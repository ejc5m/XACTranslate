using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using XACTranslate.Core.Models;

namespace XACTranslate.Core.Formats;

public static partial class XgsFormat
{
    public static void Write(GlobalSettings settings, Stream stream, XgsWriteOptions? options = null)
    {
        XactVersion version = options?.Version ?? settings.Version;
        XactPlatform platform = options?.Platform ?? settings.Platform;
    }
}
