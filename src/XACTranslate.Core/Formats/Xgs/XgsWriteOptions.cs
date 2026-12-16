using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XACTranslate.Core.Formats;

public readonly record struct XgsWriteOptions(XactVersion? Version = null, XactPlatform? Platform = null);