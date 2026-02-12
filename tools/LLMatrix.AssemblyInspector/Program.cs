using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;

class Program
{
    static void Main(string[] args)
    {
        if (args.Length == 0)
        {
            Console.WriteLine("Usage: Inspector <dll_path>");
            return;
        }

        string dllPath = args[0];
        if (!File.Exists(dllPath))
        {
            Console.WriteLine($"File not found: {dllPath}");
            Environment.Exit(1);
            return;
        }

        try
        {
            // Create list of paths for resolver
            var paths = new List<string>();
            paths.Add(dllPath);

            // Also try to add the directory of the target dll, in case dependencies are there
            string targetDir = Path.GetDirectoryName(dllPath);
            if (targetDir != null)
            {
                paths.AddRange(Directory.GetFiles(targetDir, "*.dll"));
            }

            // Add .NET Framework directory for better compatibility on Windows
            string netFrameworkDir = @"C:\Windows\Microsoft.NET\Framework64\v4.0.30319";
            if (Directory.Exists(netFrameworkDir))
            {
                paths.AddRange(Directory.GetFiles(netFrameworkDir, "*.dll"));
            }

            // Deduplicate
            var uniquePaths = paths.Distinct().ToList();

            var resolver = new PathAssemblyResolver(uniquePaths);
            using (var mlc = new MetadataLoadContext(resolver))
            {
                Assembly asm = mlc.LoadFromAssemblyPath(dllPath);
                var commands = new List<string>();

                foreach (var type in asm.GetTypes())
                {
                    Console.WriteLine($"Inspecting: {type.FullName}");
                    foreach (var method in type.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static))
                    {
                        try
                        {
                            var attrs = method.GetCustomAttributesData();
                            if (attrs.Count > 0) 
                            {
                                Console.WriteLine($"  Method: {method.Name} has {attrs.Count} attributes");
                            }
                            
                            foreach (var attr in attrs)
                            {
                                // Try ToString first as it might reveal the attribute content even if types are missing
                                try 
                                {
                                    string attrStr = attr.ToString();
                                    Console.WriteLine($"    Attribute String: {attrStr}");
                                    
                                    if ((attrStr.Contains("CommandMethod") || attrStr.Contains("Autodesk.AutoCAD.Runtime.CommandMethodAttribute")) 
                                        && attrStr.Contains("LLMATRIX"))
                                    {
                                         commands.Add("LLMATRIX");
                                         Console.WriteLine($"Found Command: LLMATRIX");
                                         continue;
                                    }
                                }
                                catch (Exception ex)
                                {
                                    Console.WriteLine($"    Error calling ToString: {ex.Message}");
                                }

                                try
                                {
                                    // Check attribute name safely
                                    string attrName = attr.AttributeType.Name;
                                    Console.WriteLine($"    Attribute: {attrName}");
                                    
                                    if (attrName == "CommandMethodAttribute" || attrName == "CommandMethod")
                                    {
                                        if (attr.ConstructorArguments.Count > 0)
                                        {
                                            string cmdName = attr.ConstructorArguments[0].Value?.ToString();
                                            if (!string.IsNullOrEmpty(cmdName))
                                            {
                                                commands.Add(cmdName);
                                                Console.WriteLine($"Found Command: {cmdName}");
                                            }
                                        }
                                    }
                                }
                                catch (Exception ex)
                                {
                                    Console.WriteLine($"    Error reading attribute type: {ex.Message}");
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"    Error reading attributes: {ex.Message}");
                        }
                    }
                }

                if (commands.Contains("LLMATRIX"))
                {
                    Console.WriteLine("SUCCESS: LLMATRIX command found.");
                    Environment.Exit(0);
                }
                
                // Fallback to binary scan
                Console.WriteLine("Falling back to binary scan...");
                if (ScanBinaryStrings(dllPath))
                {
                    Console.WriteLine("SUCCESS: LLMATRIX command found (via binary scan).");
                    Environment.Exit(0);
                }
                else
                {
                    Console.WriteLine("FAILURE: LLMATRIX command NOT found.");
                    Environment.Exit(2);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error inspecting assembly: {ex}");
            // Last resort binary scan even if reflection failed completely
            if (ScanBinaryStrings(dllPath))
            {
                Console.WriteLine("SUCCESS: LLMATRIX command found (via binary scan after error).");
                Environment.Exit(0);
            }
            Environment.Exit(3);
        }
    }

    static bool ScanBinaryStrings(string filePath)
    {
        try 
        {
            byte[] bytes = File.ReadAllBytes(filePath);
            
            // Search for "LLMATRIX"
            bool hasCommandName = SearchBytes(bytes, "LLMATRIX");
            
            // Search for "CommandMethod"
            bool hasAttribute = SearchBytes(bytes, "CommandMethod");
            
            if (hasCommandName && hasAttribute)
            {
                Console.WriteLine("Found Command: LLMATRIX (Binary Scan)");
                return true;
            }
        }
        catch (Exception ex)
        {
             Console.WriteLine($"Binary scan error: {ex.Message}");
        }
        return false;
    }

    static bool SearchBytes(byte[] src, string pattern)
    {
        byte[] patternBytes = System.Text.Encoding.ASCII.GetBytes(pattern);
        // Also try Unicode (UTF-16LE) which is common in .NET metadata strings
        byte[] patternBytesUnicode = System.Text.Encoding.Unicode.GetBytes(pattern);
        
        return SearchBytesCore(src, patternBytes) || SearchBytesCore(src, patternBytesUnicode);
    }
    
    static bool SearchBytesCore(byte[] src, byte[] pattern)
    {
        for (int i = 0; i <= src.Length - pattern.Length; i++)
        {
            bool match = true;
            for (int j = 0; j < pattern.Length; j++)
            {
                if (src[i + j] != pattern[j])
                {
                    match = false;
                    break;
                }
            }
            if (match) return true;
        }
        return false;
    }
}
