#ifndef Lib2DLL_H
#define Lib2DLL_H
// 这个头文件将提供给 C# 开发者参考（或用于 C++ 客户端） DLL导出头文件
// 需要注意的是，C# 只能调用 C 接口，不能直接调用 C
// 所有导出函数必须是 extern "C" + __declspec(dllexport/dllimport)

#ifdef Lib2DLL_EXPORTS
#define MYLIB_API __declspec(dllexport)
#else
#define MYLIB_API __declspec(dllimport)
#endif

#ifdef __cplusplus
extern "C" {
#endif

	MYLIB_API int add_int_dll(int a, int b);
	MYLIB_API int add_int_arrays_dll(const int* a, const int* b, int* result, int len);
	MYLIB_API float vector_dot_product_dll(const float* a, const float* b, int len);
	MYLIB_API int format_greeting_dll(const char* name, char* buffer, int size);

#ifdef __cplusplus
}
#endif

#endif 