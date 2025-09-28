using System;
using System.Linq;

namespace UsingDLL
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("=== C# 调用 Lib2DLL.dll 示例 ===\n");

            // 测试简单整数加法
            Console.WriteLine("1. AddInt(5, 7) = " + NativeMathLib.AddInt(5, 7));

            // 准备数组
            int[] arrA = { 1, 2, 3, 4 };
            int[] arrB = { 10, 20, 30, 40 };

            // 方式1：自动封送（黑盒）
            Console.WriteLine("\n2. 自动封送版本:");
            var result1 = NativeMathLib.AddIntArrays(arrA, arrB);
            Console.WriteLine($"   结果: [{string.Join(", ", result1)}]");

            // 方式2：手动内存管理（教学重点）
            Console.WriteLine("\n3. 手动非托管内存版本（教学演示）:");
            var result2 = NativeMathLib.AddIntArrays_Manual(arrA, arrB);
            Console.WriteLine($"   结果: [{string.Join(", ", result2)}]");

            // 验证一致性
            bool equal = result1.SequenceEqual(result2);
            Console.WriteLine($"\n✅ 两种方式结果一致: {equal}");

            // 测试点积
            float[] vec1 = { 1.0f, 2.0f, 3.0f };
            float[] vec2 = { 4.0f, 5.0f, 6.0f };
            Console.WriteLine($"\n4. 向量点积: {NativeMathLib.VectorDotProduct(vec1, vec2)}");

            // 测试字符串
            Console.WriteLine($"\n5. 问候语: \"{NativeMathLib.FormatGreeting("Alice")}\"");

            Console.WriteLine("\n--- 演示结束 ---");
            Console.ReadKey();
        }
    }
}