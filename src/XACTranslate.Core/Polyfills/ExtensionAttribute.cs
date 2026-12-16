
#if !NETCOREAPP1_0_OR_GREATER && !NET5_0_OR_GREATER && !NETSTANDARD1_0_OR_GREATER
namespace System.Runtime.CompilerServices;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class | AttributeTargets.Assembly)]
public sealed class ExtensionAttribute : Attribute { }
#endif