#if !NETCOREAPP2_0_OR_GREATER && !NET5_0_OR_GREATER && !NETSTANDARD2_1_OR_GREATER
namespace System.Collections.Generic;

internal static class StackExtensions
{
    public static bool TryPeek<T>(this Stack<T> stack, [System.Diagnostics.CodeAnalysis.MaybeNullWhen(false)] out T result)
    {
        if (stack.Count > 0)
        {
            result = stack.Peek();
            return true;
        }

        result = default(T);
        return false;
    }

    public static bool TryPop<T>(this Stack<T> stack, [System.Diagnostics.CodeAnalysis.MaybeNullWhen(false)] out T result)
    {
        if (stack.Count > 0)
        {
            result = stack.Pop();
            return true;
        }

        result = default(T);
        return false;
    }
}
#endif