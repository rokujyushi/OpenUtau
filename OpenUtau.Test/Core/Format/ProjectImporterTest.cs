using System;
using System.IO;
using System.Linq;
using OpenUtau.Api;
using OpenUtau.Core.Ustx;
using Xunit;

namespace OpenUtau.Core.Format {
    public class ProjectImporterTest : IDisposable {
        class FakeImporter : IProjectImporter {
            public string Name => "Fake";
            public string[] Extensions => new[] { "fake" };
            public string[]? LoadedFiles;

            public UProject Load(string[] files) {
                LoadedFiles = files;
                return Ufdata.LoadFromText(
                    "{\"formatVersion\":1,\"project\":{\"name\":\"p\",\"tracks\":[{\"name\":\"t\",\"notes\":[{\"key\":60,\"tickOn\":0,\"tickOff\":480,\"lyric\":\"a\"}]}],\"timeSignatures\":[{\"measurePosition\":0,\"numerator\":4,\"denominator\":4}],\"tempos\":[{\"tickPosition\":0,\"bpm\":120}],\"measurePrefix\":0}}",
                    files[0]);
            }
        }

        readonly FakeImporter importer = new FakeImporter();
        readonly string dir = Path.Combine(Path.GetTempPath(), "ou-importer-" + Guid.NewGuid().ToString("N"));

        public ProjectImporterTest() {
            Directory.CreateDirectory(dir);
            DocManager.Inst.ProjectImporters.Add(importer);
        }

        public void Dispose() {
            DocManager.Inst.ProjectImporters.Remove(importer);
            Directory.Delete(dir, true);
        }

        string Write(string name, string content) {
            var path = Path.Combine(dir, name);
            File.WriteAllText(path, content);
            return path;
        }

        [Fact]
        public void UnknownFormatGoesToMatchingImporter() {
            var file = Write("song.fake", "binary-ish content");

            var project = Formats.ReadProject(new[] { file });

            Assert.NotNull(project);
            Assert.Equal(new[] { file }, importer.LoadedFiles);
            Assert.Equal(file, project!.FilePath);
            var note = Assert.Single(project.parts.OfType<UVoicePart>().Single().notes);
            Assert.Equal(60, note.tone);
            Assert.Equal("a", note.lyric);
        }

        [Fact]
        public void PluginExtensionWinsOverContentDetection() {
            // A .vpr is a zip of JSON with "version": in it, which the SVP detection would pick up.
            var file = Write("song.fake", "PK\u0003\u0004{\"version\":{\"major\":5}}");

            var project = Formats.ReadProject(new[] { file });

            Assert.Equal(new[] { file }, importer.LoadedFiles);
            Assert.NotNull(project);
        }

        [Fact]
        public void BuiltInExtensionIsNotSentToImporter() {
            var file = Write("song.ufdata",
                "{\"formatVersion\":1,\"project\":{\"name\":\"p\",\"tracks\":[],\"timeSignatures\":[],\"tempos\":[{\"tickPosition\":0,\"bpm\":120}],\"measurePrefix\":0}}");

            Formats.ReadProject(new[] { file });

            Assert.Null(importer.LoadedFiles);
        }

        [Fact]
        public void UnknownFormatWithoutImporterStillFails() {
            var file = Write("song.other", "nothing");

            Assert.Throws<FileFormatException>(() => Formats.ReadProject(new[] { file }));
        }

        [Fact]
        public void DefaultCanImportChecksExtensionIgnoringCase() {
            IProjectImporter i = importer;
            Assert.True(i.CanImport(new[] { "a/B.FAKE" }));
            Assert.False(i.CanImport(new[] { "a/b.vpr" }));
            Assert.False(i.CanImport(Array.Empty<string>()));
        }
    }
}
