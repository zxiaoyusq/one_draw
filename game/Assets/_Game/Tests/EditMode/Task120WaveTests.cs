using NUnit.Framework;
using UnityEditor;

namespace OneStrokeDemon.Tests
{
    public sealed class Task120WaveTests
    {
        [Test]
        public void TemporaryTwoWaveConfigsHaveExpectedCounts()
        {
            var wave1 = AssetDatabase.LoadAssetAtPath<WaveConfig>("Assets/_Game/Data/Waves/TASK120_Wave01.asset");
            var wave2 = AssetDatabase.LoadAssetAtPath<WaveConfig>("Assets/_Game/Data/Waves/TASK120_Wave02.asset");

            Assert.That(wave1, Is.Not.Null);
            Assert.That(wave2, Is.Not.Null);
            Assert.That(wave1.TotalEnemyCount, Is.EqualTo(3));
            Assert.That(wave2.TotalEnemyCount, Is.EqualTo(4));
            Assert.That(wave2.SpawnSequences.Length, Is.EqualTo(2));
            Assert.That(wave2.SpawnSequences[1].PathIndex, Is.EqualTo(1));
        }
    }
}
