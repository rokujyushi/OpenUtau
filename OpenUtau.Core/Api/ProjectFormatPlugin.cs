using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using OpenUtau.Core.Ustx;

namespace OpenUtau.Api {
    /// <summary>
    /// Reads a project file format that OpenUtau does not support itself.
    /// </summary>
    /// <remarks>
    /// Put a public, non-abstract class with a parameterless constructor in a plugin dll under the Plugins folder.
    /// OpenUtau creates one instance at startup. Files with a built-in extension (ustx, vsqx, ust, mid, midi,
    /// ufdata, musicxml, xml, svp) are read by OpenUtau and reach an importer only if their content is not recognized;
    /// any other file is offered to the importers first.
    /// </remarks>
    public interface IProjectImporter {
        /// <summary>Name shown in the file dialog, e.g. "VOCALOID 5 (UtaFormatix)".</summary>
        string Name { get; }

        /// <summary>File extensions this importer reads, without the dot, e.g. "vpr".</summary>
        string[] Extensions { get; }

        /// <summary>
        /// Whether this importer can read the files. The default checks the extension of the first file.
        /// </summary>
        bool CanImport(string[] files) {
            if (files.Length == 0) {
                return false;
            }
            var ext = Path.GetExtension(files[0]).TrimStart('.');
            return Extensions.Any(e => string.Equals(e, ext, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Reads the files into a new project. Throw to report a failure; the message is shown to the user.
        /// </summary>
        UProject Load(string[] files);
    }

    public enum ExportOptionKind {
        /// <summary>A check box. The value is a <see cref="bool"/>.</summary>
        Bool,
        /// <summary>A drop-down of <see cref="ExportOption.Choices"/>. The value is the chosen <see cref="string"/>.</summary>
        Choice,
    }

    /// <summary>A setting the user picks before exporting.</summary>
    public class ExportOption {
        /// <summary>Key in the options passed to <see cref="IProjectExporter.Export"/>.</summary>
        public string Key { get; }
        /// <summary>Label shown to the user.</summary>
        public string Name { get; }
        public ExportOptionKind Kind { get; }
        /// <summary>A <see cref="bool"/> for <see cref="ExportOptionKind.Bool"/>, one of <see cref="Choices"/> for <see cref="ExportOptionKind.Choice"/>.</summary>
        public object DefaultValue { get; }
        public string[] Choices { get; }

        public ExportOption(string key, string name, bool defaultValue) {
            Key = key;
            Name = name;
            Kind = ExportOptionKind.Bool;
            DefaultValue = defaultValue;
            Choices = Array.Empty<string>();
        }

        public ExportOption(string key, string name, string[] choices, string defaultValue) {
            if (!choices.Contains(defaultValue)) {
                throw new ArgumentException("The default value must be one of the choices.", nameof(defaultValue));
            }
            Key = key;
            Name = name;
            Kind = ExportOptionKind.Choice;
            DefaultValue = defaultValue;
            Choices = choices;
        }
    }

    /// <summary>
    /// Writes the project in a format that OpenUtau does not support itself.
    /// </summary>
    /// <remarks>
    /// Put a public, non-abstract class with a parameterless constructor in a plugin dll under the Plugins folder.
    /// Each exporter appears under File > Export Project.
    /// </remarks>
    public interface IProjectExporter {
        /// <summary>Menu label, e.g. "VOCALOID 5 (.vpr)".</summary>
        string Name { get; }

        /// <summary>File extension, without the dot, e.g. "vpr".</summary>
        string Extension { get; }

        /// <summary>Settings to ask the user for before choosing the file. Empty to ask nothing.</summary>
        ExportOption[] Options => Array.Empty<ExportOption>();

        /// <summary>
        /// Writes the project to <paramref name="path"/>. Throw to report a failure; the message is shown to the user.
        /// </summary>
        /// <param name="options">The user's choice for each of <see cref="Options"/>, by key.</param>
        void Export(UProject project, string path, IReadOnlyDictionary<string, object> options);
    }
}
