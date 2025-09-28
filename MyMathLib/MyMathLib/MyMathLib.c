#include <string.h>
#include <stdio.h>
#include "MyMathLib.h"

int add_int(int a, int b) {
    return a + b;
}

int add_int_arrays(const int* arr_a, const int* arr_b, int* result, int len) {
    if (!arr_a || !arr_b || !result || len <= 0) {
        return -1; // 输入无效
    }
    for (int i = 0; i < len; ++i) {
        result[i] = arr_a[i] + arr_b[i];
    }
    return 0; // 成功
}

float vector_dot_product(const FloatVector* vec_a, const FloatVector* vec_b) {
    if (!vec_a || !vec_b || !vec_a->data || !vec_b->data) {
        return 0.0f;
    }
    if (vec_a->len <= 0 || vec_b->len <= 0 || vec_a->len != vec_b->len) {
        return 0.0f;
    }

    float sum = 0.0f;
    for (int i = 0; i < vec_a->len; ++i) {
        sum += vec_a->data[i] * vec_b->data[i];
    }
    return sum;
}

int format_greeting(const char* name, char* buffer, int buffer_size) {
    const char* actual_name = (name && name[0]) ? name : "Guest";
    int required_len = snprintf(NULL, 0, "Hello, %s!", actual_name);

    if (required_len < 0) {
        return -1; // 格式化失败
    }

    if (!buffer || buffer_size <= 0) {
        return required_len; // 仅查询所需长度
    }

    if (buffer_size <= required_len) {
        return -2; // 缓冲区太小
    }

    snprintf(buffer, (size_t)buffer_size, "Hello, %s!", actual_name);
    return required_len;
}