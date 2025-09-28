using System;

namespace UsingDLL
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== C# 通过静态类调用原生 DLL ===\n");

            try
            {
                // 测试 1: 简单加法
                int sum = NativeMethods.AddInt(10, 20);
                Console.WriteLine($"AddInt(10, 20) = {sum}");

                // 测试 2: 数组相加
                int[] a = { 1, 2, 3 };
                int[] b = { 4, 5, 6 };
                int[] result = NativeMethods.AddIntArrays(a, b);
                Console.WriteLine($"AddIntArrays: [{string.Join(", ", result)}]");

                // 测试 3: 向量点积
                float[] v1 = { 1.0f, 2.0f, 3.0f };
                float[] v2 = { 4.0f, 5.0f, 6.0f };
                float dot = NativeMethods.VectorDotProduct(v1, v2);
                Console.WriteLine($"VectorDotProduct = {dot:F2}");

                // 测试 4: 字符串格式化
                string greeting = NativeMethods.FormatGreeting("Alice");
                Console.WriteLine($"Greeting: {greeting}");

                // 测试默认名称
                string defaultGreeting = NativeMethods.FormatGreeting(null);
                Console.WriteLine($"Default Greeting: {defaultGreeting}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($" 错误: {ex.Message}");
            }

            Console.WriteLine("\n 演示完成！");
            Console.ReadKey();
        }
    }
}