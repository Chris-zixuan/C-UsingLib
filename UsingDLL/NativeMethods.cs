using System;
using System.Runtime.InteropServices;
using System.Text;

namespace UsingDLL
{
    /// <summary>
    /// 封装对 Lib2DLL.dll 的原生调用
    /// 所有方法均为线程安全（假设底层 C 函数无全局状态）
    /// </summary>
    public static class NativeMethods
    {
        private const string DllName = "Lib2DLL.dll";

        // ========== 原始 P/Invoke 声明（私有） ==========

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        private static extern int add_int_dll(int a, int b);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        private static extern int add_int_arrays_dll(
            int[] arr_a,
            int[] arr_b,
            int[] result,
            int len);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        private static extern float vector_dot_product_dll(
            float[] vec_a,
            float[] vec_b,
            int len);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        private static extern int format_greeting_dll(
            string name,
            StringBuilder buffer,
            int buffer_size);

        // ========== 公共 C# 友好接口 ==========

        public static int AddInt(int a, int b)
        {
            return add_int_dll(a, b);
        }

        public static int[] AddIntArrays(int[] a, int[] b)
        {
            if (a == null || b == null)
                throw new ArgumentNullException("Input arrays cannot be null.");
            if (a.Length != b.Length)
                throw new ArgumentException("Arrays must have the same length.");

            int[] result = new int[a.Length];
            int errorCode = add_int_arrays_dll(a, b, result, a.Length);
            if (errorCode != 0)
                throw new InvalidOperationException($"add_int_arrays failed with error code: {errorCode}");

            return result;
        }

        public static float VectorDotProduct(float[] a, float[] b)
        {
            if (a == null || b == null)
                throw new ArgumentNullException("Input vectors cannot be null.");
            if (a.Length != b.Length)
                throw new ArgumentException("Vectors must have the same length.");

            return vector_dot_product_dll(a, b, a.Length);
        }

        public static string FormatGreeting(string name)
        {
            // 第一次调用：获取所需缓冲区大小
            int requiredSize = format_greeting_dll(name, null, 0);
            if (requiredSize <= 0)
                throw new InvalidOperationException("Failed to compute greeting buffer size.");

            // 分配足够缓冲区（+1 为 '\0'，但 StringBuilder 会处理）
            var buffer = new StringBuilder(requiredSize + 1);
            int result = format_greeting_dll(name, buffer, buffer.Capacity);

            if (result != requiredSize)
                throw new InvalidOperationException("Greeting formatting failed or buffer mismatch.");

            return buffer.ToString();
        }
    }
}