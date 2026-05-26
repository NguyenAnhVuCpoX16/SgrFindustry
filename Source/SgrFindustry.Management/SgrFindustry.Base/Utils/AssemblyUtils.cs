using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace SgrFindustry.Base
{
    public static class AssemblyUtils
    {
        public static Assembly[]? AssembliesUI => AllAssembly.Where(x => x.FullName.Contains("UI")).ToArray();


        public static List<Assembly> AllAssembly = new List<Assembly>();


        public static void Initialize()
        {
            string path = AppContext.BaseDirectory;
            var dlls = Directory.GetFiles(path, "Sgr*.dll");
            foreach (var dll in dlls)
            {
                try
                {
                    var assemblyName =  AssemblyName.GetAssemblyName(dll);
                    var assembly = Assembly.Load(assemblyName);
                    AllAssembly.Add(assembly);
                    Console.WriteLine($"Load Assembly: {assembly.FullName}");
                }
                catch
                {

                }
            }
        }
    }
}
