using System;
using System.IO;

namespace Confluent.Kafka.Impl
{
    /// <summary>
    /// Based on Internal.Microsoft.DotNet.PlatformAbstractions.Native.PlatformApis
    /// https://github.com/xunit/visualstudio.xunit/blob/613251df49602256c49001501c71e1f42bc82df9/src/xunit.runner.visualstudio/Utility/AssemblyResolution/Microsoft.DotNet.PlatformAbstractions/Native/PlatformApis.cs
    /// Code is not consumed directly because this would require adding dependency for Microsoft.DotNet.PlatformAbstractions.
    /// Support for this package was removed in .Net 5:
    /// https://docs.microsoft.com/en-us/dotnet/core/compatibility/core-libraries/5.0/platformabstractions-package-removed
    /// </summary>
    class PlatformApis
    {
        private static readonly Lazy<PlatformApis.DistroInfo> _distroInfo = new Lazy<PlatformApis.DistroInfo>(new Func<PlatformApis.DistroInfo>(PlatformApis.LoadDistroInfo));

        public static string GetOSName()
        {
            return PlatformApis.GetDistroId() ?? "Linux";
        }

        public static string GetOSVersion()
        {
            return PlatformApis.GetDistroVersionId() ?? string.Empty;
        }

        public static bool IsAlpine() => PlatformApis._distroInfo.Value?.IsAlpine ?? false;

        private static string GetDistroId() => PlatformApis._distroInfo.Value?.Id;
        private static string GetDistroVersionId() => PlatformApis._distroInfo.Value?.VersionId;

        private static DistroInfo LoadDistroInfo()
        {
            return File.Exists("/etc/os-release")
                ? LoadDistroInfo(File.ReadAllLines("/etc/os-release"))
                : null;
        }

        internal static DistroInfo LoadDistroInfo(string[] lines)
        {
            var distroInfo = new DistroInfo();
            foreach (string str in lines)
            {
                if (str.StartsWith("ID=", StringComparison.Ordinal))
                    distroInfo.Id = str.Substring(3).Trim('"', '\'');
                else if (str.StartsWith("ID_LIKE=", StringComparison.Ordinal))
                    distroInfo.IdLike = str.Substring(8).Trim('"', '\'');
                else if (str.StartsWith("VERSION_ID=", StringComparison.Ordinal))
                    distroInfo.VersionId = str.Substring(11).Trim('"', '\'');
            }

            return NormalizeDistroInfo(distroInfo);
        }

        private static DistroInfo NormalizeDistroInfo(
          DistroInfo distroInfo)
        {
            string versionId = distroInfo.VersionId;
            int length = versionId != null ? versionId.IndexOf('.') : -1;
            if (length != -1 && distroInfo.Id == "alpine")
                length = distroInfo.VersionId.IndexOf('.', length + 1);
            if (length != -1 && (distroInfo.Id == "rhel" || distroInfo.Id == "alpine"))
                distroInfo.VersionId = distroInfo.VersionId.Substring(0, length);
            return distroInfo;
        }

        internal class DistroInfo
        {
            public string Id;
            public string IdLike;
            public string VersionId;

            public bool IsAlpine =>
                string.Equals(Id, "alpine", StringComparison.OrdinalIgnoreCase) ||
                (IdLike != null && Array.Exists(IdLike.Split(' '),
                    id => id.Equals("alpine", StringComparison.OrdinalIgnoreCase)));
        }
    }
}
