// C++ 编写的 DLL 胶水层，封装 C 静态库
#include "pch.h"
#define Lib2DLL_EXPORTS      // 必须在包含 Lib2DLL.h 前定义！
#include "Lib2DLL.h"        // 导出接口声明（定义 MYLIB_API）
#include "MyMathLib.h"      // 原始 C 静态库接口

// 注意：MyMathLib.h 必须包含 extern "C" 包裹，否则链接失败

extern "C" {
    MYLIB_API int add_int_dll(int a, int b) {
        return add_int(a, b);
    }

    MYLIB_API int add_int_arrays_dll(const int* arr_a, const int* arr_b, int* result, int len) {
        return add_int_arrays(arr_a, arr_b, result, len);
    }

    MYLIB_API float vector_dot_product_dll(const float* a, const float* b, int len) {
        if (!a || !b || len <= 0) return 0.0f;
        FloatVector va = { a, len };
        FloatVector vb = { b, len };
        return vector_dot_product(&va, &vb);
    }

    MYLIB_API int format_greeting_dll(const char* name, char* buffer, int buffer_size) {
        return format_greeting(name, buffer, buffer_size);
    }
}