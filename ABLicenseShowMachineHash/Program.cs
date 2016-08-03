#region License
// Copyright (c) 2014 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using AB.License.Helpers;
using System;

namespace AB.License.Check
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("AvioBrain License Machine Hash");
            Console.WriteLine();
            Console.WriteLine("Current machine hash: ");
            Console.WriteLine(ABMachineId.GetIdentifierHash());
            Console.WriteLine();
            Console.WriteLine("Press any key to exit.");
            Console.ReadKey();
        }
    }
}
