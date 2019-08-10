using System;
using System.Collections.Generic;
using UnityEditor.Compilation;

namespace MukioI18n
{
    public class TranslateMsgAttributeFinder
    {
        public static void FindAll(MukioPotGenerator pot)
        {
            var assemblies = AppDomain.CurrentDomain.GetAssemblies();
            var gameAssemblies = CompilationPipeline.GetAssemblies();

            HashSet<string> nameSet = new HashSet<string>();
            foreach (var item in gameAssemblies) nameSet.Add(item.name);

            foreach (var assembly in assemblies)
            {
                // 过滤不需要的东西
                var assemblyName = assembly.GetName().Name;
                if (!nameSet.Contains(assemblyName)) continue;

                var types = assembly.GetTypes();
                foreach (var type in types)
                {
                    TranslateMsgAttribute[] attrs = type.GetCustomAttributes(typeof(TranslateMsgAttribute), true) as TranslateMsgAttribute[];
                    foreach (var attr in attrs)
                    {
                        pot.AddString(attr.Message, type.FullName);
                    }
                }
            }
        }
    }
}
