using UnityEngine;

namespace TechLine.Core
{
    public static class VersionInfo
    {
        public static string Summary => $"TechLine | Unity {Application.unityVersion} | build {Application.version}";
    }
}
