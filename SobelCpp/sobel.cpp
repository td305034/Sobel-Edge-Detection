#include "sobel.h"
#include "pch.h"
#include <cstdint>
#include <windows.h>
#include <cmath>
#include <algorithm>


extern "C" __declspec(dllexport) void sobel(unsigned char* pixelData, unsigned char* resultData, int width, int height, int stride) {
    uint8_t* input = static_cast<uint8_t*>(pixelData);
    uint8_t* output = static_cast<uint8_t*>(resultData);


    for (int y = 1; y < height - 1; ++y) {
        for (int x = 1; x < width - 1; ++x) {
            int gx = 0;
            int gy = 0;
            int g = 0;

            gx = -input[(y - 1)*stride + (x - 1)] + input[(y - 1)*stride + (x + 1)]
                - 2 * input[y*stride + (x - 1)] + 2 * input[y*stride + (x + 1)]
                - input[(y + 1)*stride + (x - 1)] + input[(y + 1)*stride + (x + 1)];
            gy = input[(y - 1) * stride + (x - 1)] + 2 * input[(y - 1) * stride + x]
                + input[(y - 1) * stride + (x + 1)] - input[(y + 1) * stride + (x - 1)]
                - 2 * input[(y + 1) * stride + x] - input[(y + 1) * stride + (x + 1)];

            gx = std::abs(gx);
            gy = std::abs(gy);
            g = min(255, gx + gy);
            output[y * stride + x] = static_cast<uint8_t>(g);
        }
    }
}