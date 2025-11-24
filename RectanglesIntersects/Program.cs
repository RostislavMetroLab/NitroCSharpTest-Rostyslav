using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace RectanglesIntersects
{
    public class Program
    {
        public static void Main(string[] args)
        {
            if (args.Length != 1)
            {
                Console.WriteLine("Usage: RectangleIntersections <jsonfile>");
                return;
            }

            string jsonFile = args[0];

            try
            {
                var parser = new RectanglesFileParser(jsonFile, Console.WriteLine);

                parser.OutputIntersections();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}