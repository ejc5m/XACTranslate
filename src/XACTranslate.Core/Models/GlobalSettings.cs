using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace XACTranslate.Core.Models;

public sealed class GlobalSettings
{
    //Maybe defaults?
    public XactVersion Version { get; set; }
    public XactPlatform Platform { get; set; }

    private readonly Dictionary<uint, RpcCurve> _rpcCurvesByOffset = [];
    private readonly Dictionary<RpcCurve, uint> _offsetsByRpcCurve = [];

    private readonly Dictionary<uint, DspPreset> _dspPresetsByOffset = [];
    private readonly Dictionary<DspPreset, uint> _offsetsByDspPreset = [];

    internal void ClearOffsetMaps()
    {
        _rpcCurvesByOffset.Clear();
        _offsetsByRpcCurve.Clear();
        _dspPresetsByOffset.Clear();
        _offsetsByDspPreset.Clear();
    }

    internal void RegisterRpcCurveOffset(RpcCurve curve, uint offset)
    {
        _rpcCurvesByOffset[offset] = curve;
        _offsetsByRpcCurve[curve] = offset;
    }

    internal void RegisterDspPresetOffset(DspPreset preset, uint offset)
    {
        _dspPresetsByOffset[offset] = preset;
        _offsetsByDspPreset[preset] = offset;
    }
}
