using System.Collections;
using NUnit.Framework;
using TechLine.Core;
using UnityEngine;
using UnityEngine.TestTools;

namespace TechLine.Tests.PlayMode
{
    public sealed class SmokeTests
    {
        [UnityTest]
        public IEnumerator DebugHud_BootstrapsAutomatically()
        {
            yield return null;
            Assert.That(Object.FindAnyObjectByType<DebugHud>(), Is.Not.Null);
        }
    }
}
