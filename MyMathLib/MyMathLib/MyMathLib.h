#ifndef MYMATHLIB_H
#define MYMATHLIB_H

#ifdef __cplusplus
extern "C" {
#endif
	// 定义浮点向量结构体（C 兼容）
	typedef struct {
		const float* data;  // 指向浮点数组
		int len;            // 向量长度
	} FloatVector;

	// 计算两个整数之和
	int add_int(int a, int b);

	// 计算两个数组之和
	int add_int_arrays(const int* arr_a, const int* arr_b, int* result, int len);

	// 计算两个 float 向量的点积
	// 要求：len > 0，vec_a 和 vec_b 非空
	float vector_dot_product(const FloatVector* vec_a, const FloatVector* vec_b);


	// 安全地格式化问候语到输出缓冲区
	// 返回写入的字符数（不含 '\0'），若 buffer 为 NULL 或 size == 0 则返回所需长度
	int format_greeting(const char* name, char* buffer, int buffer_size);

#ifdef __cplusplus
}
#endif

#endif // MYCLIB_H