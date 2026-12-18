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
    public static GlobalSettings Read(Stream stream)
    {
        throw new NotImplementedException();
    }

    private static List<Category> ReadCategories(EndianBinaryReader reader, ushort count)
    {
    }

    private static List<Variable> ReadVariables(EndianBinaryReader reader, ushort count)
    {
    }

    private static void ReadRpcCurves(EndianBinaryReader reader, ushort count, GlobalSettings settings)
    {
    }

    private static void ReadDspPresets(EndianBinaryReader reader, ushort presetCount, ushort paramCount, GlobalSettings settings)
    {
    }
}
