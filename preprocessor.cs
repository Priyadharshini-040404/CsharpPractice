#define DEBUG        // Defining a symbol
//#define PRODUCTION // Uncomment this to test conditional compilation
#undef UNUSED        // Removing a symbol if already defined

using System;

namespace PreprocessorDemo
{
    class Program
    {
        static void Main()
        {
            // ---------------------------
            // #if, #elif, #else, #endif
            // ---------------------------
#if DEBUG
            Console.WriteLine("DEBUG mode code is running");
#elif PRODUCTION
            Console.WriteLine("PRODUCTION mode code is running");
#else
            Console.WriteLine("No mode defined");
#endif

            // ---------------------------
            // #warning and #error
            // ---------------------------
#if DEBUG
#warning This is a compiler WARNING: Debug mode should not be used in production.
#endif

#if TESTING
#error Compilation stopped! Testing code should not be deployed.
#endif

            // ---------------------------
            // #region and #endregion
            // ---------------------------
            #region Variables
            int a = 10;
            int b = 20;
            #endregion

            #region Methods
            int sum = Add(a, b);
            Console.WriteLine($"Sum = {sum}");
            #endregion

            // ---------------------------
            // #line
            // ---------------------------
#line 200 "FakeFile.cs"
            Console.WriteLine("This line appears as line 200 in FakeFile.cs during debugging.");
#line default
#line hidden
            Console.WriteLine("This line number will be hidden in debugging.");
#line default

            // ---------------------------
            // #pragma (disable/restore warning)
            // ---------------------------
#pragma warning disable 0168
            int unusedVar; // Normally gives a warning, but disabled here
#pragma warning restore 0168

            Console.WriteLine("Program executed successfully.");
        }

        static int Add(int x, int y)
        {
            return x + y;
        }
    }
}
