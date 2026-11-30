using System;
using System.IO;
using FiveDaysOfHaze.Core;
using NUnit.Framework;

namespace FiveDaysOfHaze.Tests
{
    public sealed class SaveSystemTests
    {
        private string _directory;
        private string _path;
        private SaveSystem _save;

        [SetUp]
        public void SetUp()
        {
            _directory = Path.Combine(Path.GetTempPath(), "FiveDaysOfHazeTests", Guid.NewGuid().ToString("N"));
            _path = Path.Combine(_directory, "save.json");
            _save = new SaveSystem(_path);
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(_directory))
            {
                Directory.Delete(_directory, true);
            }
        }

        private static SaveData Sample()
        {
            return new SaveData
            {
                day = 3,
                corruption = 42.5f,
                suspicion = 67f,
                busted = true,
                personalMoney = 750_000_000L,
                flags = new[] { "KoperDiterima", "RekamanDihapus" },
                processedDocuments = new[] { "doc.memo", "doc.kuitansi" },
                pendingInspectorDay = 4
            };
        }

        [Test]
        public void SaveThenLoad_RoundTripsValues()
        {
            Assert.IsTrue(_save.Save(Sample()));
            Assert.IsTrue(_save.TryLoad(out var loaded));

            Assert.AreEqual(3, loaded.day);
            Assert.AreEqual(42.5f, loaded.corruption);
            Assert.AreEqual(67f, loaded.suspicion);
            Assert.IsTrue(loaded.busted);
            Assert.AreEqual(750_000_000L, loaded.personalMoney);
            CollectionAssert.AreEquivalent(new[] { "KoperDiterima", "RekamanDihapus" }, loaded.flags);
            CollectionAssert.AreEquivalent(new[] { "doc.memo", "doc.kuitansi" }, loaded.processedDocuments);
            Assert.AreEqual(4, loaded.pendingInspectorDay);
            Assert.AreEqual(SaveSystem.CurrentVersion, loaded.version);
        }

        [Test]
        public void LoadMissingFile_ReturnsFalse()
        {
            Assert.IsFalse(_save.Exists);
            Assert.IsFalse(_save.TryLoad(out var loaded));
            Assert.IsNull(loaded);
        }

        [Test]
        public void LoadCorruptJson_ReturnsFalse()
        {
            Directory.CreateDirectory(_directory);
            File.WriteAllText(_path, "{ this is not json");

            Assert.IsFalse(_save.TryLoad(out var loaded));
            Assert.IsNull(loaded);
        }

        [Test]
        public void LoadUnsupportedVersion_ReturnsFalse()
        {
            var unsupported = Sample();
            unsupported.version = 99;
            var json = SaveSystem.ToJson(unsupported);
            Directory.CreateDirectory(_directory);
            File.WriteAllText(_path, json);

            Assert.IsFalse(_save.TryLoad(out var loaded));
            Assert.IsNull(loaded);
        }

        [Test]
        public void Delete_RemovesExistingFile()
        {
            Assert.IsTrue(_save.Save(Sample()));
            Assert.IsTrue(_save.Exists);

            Assert.IsTrue(_save.Delete());
            Assert.IsFalse(_save.Exists);
        }

        [Test]
        public void Save_OverwritesPreviousData()
        {
            Assert.IsTrue(_save.Save(Sample()));

            var next = Sample();
            next.day = 4;
            next.corruption = 5f;
            next.flags = new[] { "SegelDicabut" };
            Assert.IsTrue(_save.Save(next));

            Assert.IsTrue(_save.TryLoad(out var loaded));
            Assert.AreEqual(4, loaded.day);
            Assert.AreEqual(5f, loaded.corruption);
            CollectionAssert.AreEqual(new[] { "SegelDicabut" }, loaded.flags);
        }
    }
}
