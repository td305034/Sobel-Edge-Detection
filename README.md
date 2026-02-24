# Sobel Edge Detection Benchmark

A performance comparison tool that implements the **Sobel Edge Detection** algorithm. The main goal of this project is comparison of time exectution between high level language code and low level SIMD instructions. It also analyzes multithreading capabilities.

## Features

* Detects edges in .bmp files using Sobel operator.
* Multi-threading: choose between 1 and 64 threads
* High-level implementation in C++ for baseline performance.
* Low-level optimized implementation in asm for maximum execution speed.
* Real-time execution time measurement and displaying it on graph.

## Performance Visualization

The application includes a built-in charting module to visualize the measurements.

* **X-Axis:** Number of threads.
* **Y-Axis:** Execution time (ms).
* **Legend:**
    * **Blue:** C++ Implementation.
    * **Orange:** x64 Assembly Implementation.
 
## Tech Stack

* C# (.NET WinForms)
* C++ (DLL)
* x64 Assembly (DLL)

---

## Getting Started

### Requirements

* Visual Studio 2019/2022.
* Any CPU with AVX instructions (basically anything after 2011).

### Installing and running

* Clone the repository.
* Open SobelEdgeDetection.sln in Visual Studio.
* Set solution platform to x64 and build mode to release.
* Build asm and cpp projects.
* Build the solution.
* Run the program.


## Author

Tomasz Drzewiński

Assembly languages lecture

2024

## Version History

* 0.1
    * Initial Release

## Acknowledgments

* [asm instructions with explanations](https://www.felixcloutier.com/x86/)
