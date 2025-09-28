using System;
using System.Runtime.InteropServices;
using System.Text;

namespace UsingDLL
{
    /// <summary>
    /// 封装对 Lib2DLL.dll 的原生调用（基于 Lib2DLL.h 头文件）
    /// 所有方法均为线程安全（假设底层 C 函数无全局状态）
    /// </summary>
    public static class NativeMathLib
    {
        private const string DllName = "Lib2DLL.dll";

        // ========== P/Invoke 声明（严格对应 Lib2DLL.h） ==========

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        private static extern int add_int_dll(int a, int b);

        // 注意：C 函数签名为 (const int*, const int*, int*, int)
        // .NET 支持将 int[] 自动 marshaled 为 int*（可读/写）
        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        private static extern int add_int_arrays_dll(
            int[] a,
            int[] b,
            int[] result,
            int len);

        // 手动版本：使用 IntPtr 显式传递非托管指针（教学用）
        [DllImport(DllName, EntryPoint = "add_int_arrays_dll", CallingConvention = CallingConvention.Cdecl)]
        private static extern int add_int_arrays_dll_raw(
            IntPtr a,
            IntPtr b,
            IntPtr result,
            int len);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        private static extern float vector_dot_product_dll(
            float[] a,
            float[] b,
            int len);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        private static extern int format_greeting_dll(
            string name,
            StringBuilder buffer,
            int size);

        // ========== 公共接口 ==========

        public static int AddInt(int a, int b)
        {
            return add_int_dll(a, b);
        }

        /// <summary>
        /// 自动封送版本：.NET 自动处理内存固定与拷贝（推荐日常使用）
        /// </summary>
        public static int[] AddIntArrays(int[] a, int[] b)
        {
            if (a == null || b == null)
                throw new ArgumentNullException("Input arrays cannot be null.");
            if (a.Length != b.Length)
                throw new ArgumentException("Arrays must have the same length.");

            int[] result = new int[a.Length];
            int errorCode = add_int_arrays_dll(a, b, result, a.Length);
            if (errorCode != 0)
                throw new InvalidOperationException($"add_int_arrays_dll failed with error code: {errorCode}");

            return result;
        }

        /// <summary>
        /// 【教学专用】手动管理非托管内存版本
        /// 演示 Marshal.AllocHGlobal / Copy / FreeHGlobal 全流程
        /// 完全对应 C 函数的 (const int*, const int*, int*, int) 签名
        /// </summary>
        public static int[] AddIntArrays_Manual(int[] a, int[] b)
        {
            if (a == null || b == null)
                throw new ArgumentNullException("Input arrays cannot be null.");
            if (a.Length != b.Length)
                throw new ArgumentException("Arrays must have the same length.");

            int len = a.Length;
            int byteSize = len * sizeof(int);

            IntPtr ptrA = IntPtr.Zero;
            IntPtr ptrB = IntPtr.Zero;
            IntPtr ptrResult = IntPtr.Zero;

            try
            {
                // 1. 分配非托管内存
                ptrA = Marshal.AllocHGlobal(byteSize);
                ptrB = Marshal.AllocHGlobal(byteSize);
                ptrResult = Marshal.AllocHGlobal(byteSize);

                // 2. 托管 → 非托管
                Marshal.Copy(a, 0, ptrA, len);
                Marshal.Copy(b, 0, ptrB, len);

                // 3. 调用非托管函数（传原始指针）
                int errorCode = add_int_arrays_dll_raw(ptrA, ptrB, ptrResult, len);
                if (errorCode != 0)
                    throw new InvalidOperationException($"add_int_arrays_dll_raw failed with error code: {errorCode}");

                // 4. 非托管 → 托管
                int[] result = new int[len];
                Marshal.Copy(ptrResult, result, 0, len);

                return result;
            }
            finally
            {
                // 5. 安全释放非托管内存（即使异常）
                if (ptrA != IntPtr.Zero) Marshal.FreeHGlobal(ptrA);
                if (ptrB != IntPtr.Zero) Marshal.FreeHGlobal(ptrB);
                if (ptrResult != IntPtr.Zero) Marshal.FreeHGlobal(ptrResult);
            }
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
                throw new InvalidOperationException("Failed to compute required buffer size.");

            var buffer = new StringBuilder(requiredSize + 1); // +1 for safety
            int result = format_greeting_dll(name, buffer, buffer.Capacity);

            if (result != requiredSize)
                throw new InvalidOperationException("Greeting formatting failed.");

            return buffer.ToString();
        }
    }
}