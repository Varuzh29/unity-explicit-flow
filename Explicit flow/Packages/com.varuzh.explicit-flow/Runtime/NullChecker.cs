namespace Varuzh.ExplicitFlow
{
    internal static class NullChecker
    {
        public static bool IsNull<T>(T value)
        {
            if (value is null) return true;
            if (value is UnityEngine.Object unityObject) return unityObject == null;
            return false;
        }
    }
}