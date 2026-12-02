// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.


using System.Reflection;

namespace SynDev.Endstack.VirtualMachine.Extensions;

public static class AssemblyExtensions
{
    extension(Assembly assembly)
    {
        public IEnumerable<(string ResourceName, Stream Stream)> GetBundledResources(string directoryPrefix)
        {
            string prefixWithDot = directoryPrefix.EndsWith('.')
                ? directoryPrefix
                : $"{directoryPrefix}.";


            foreach (string resourceName in assembly.GetManifestResourceNames())
            {
                if (!resourceName.StartsWith(prefixWithDot, StringComparison.Ordinal))
                    continue;

                string relativeName = resourceName[prefixWithDot.Length..];

                Stream? stream = assembly.GetManifestResourceStream(resourceName);
                if (stream is not null)
                {
                    yield return (relativeName, stream);
                }
            }
        }
    }
}
