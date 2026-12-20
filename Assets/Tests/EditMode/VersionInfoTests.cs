using NUnit.Framework;
using TechLine.Core;
using UnityEngine;

namespace TechLine.Tests.EditMode
{
    public sealed class VersionInfoTests
    {
        [Test]
        public void Summary_ContainsProductName()
        {
            Assert.That(VersionInfo.Summary, Does.Contain("TechLine"));
        }

        [Test]
        public void Summary_ContainsUnityVersion()
        {
            Assert.That(VersionInfo.Summary, Does.Contain(Application.unityVersion));
        }
    }
}
