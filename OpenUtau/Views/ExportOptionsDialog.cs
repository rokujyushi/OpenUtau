using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using OpenUtau.Api;

namespace OpenUtau.App.Views {
    /// <summary>
    /// Asks for the <see cref="ExportOption"/>s of an exporter plugin: a check box or a drop-down for each.
    /// </summary>
    public class ExportOptionsDialog : Window {
        readonly ExportOption[] options;
        readonly Dictionary<string, Control> inputs = new Dictionary<string, Control>();

        public bool Confirmed { get; private set; }

        public ExportOptionsDialog(string title, ExportOption[] options) {
            this.options = options;
            Title = title;
            Width = 380;
            SizeToContent = SizeToContent.Height;
            CanResize = false;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;

            var panel = new StackPanel { Margin = new Avalonia.Thickness(12), Spacing = 8 };
            foreach (var option in options) {
                if (option.Kind == ExportOptionKind.Bool) {
                    var checkBox = new CheckBox {
                        Content = option.Name,
                        IsChecked = option.DefaultValue is bool b && b,
                    };
                    inputs[option.Key] = checkBox;
                    panel.Children.Add(checkBox);
                } else {
                    var comboBox = new ComboBox {
                        ItemsSource = option.Choices,
                        SelectedItem = option.DefaultValue,
                        HorizontalAlignment = HorizontalAlignment.Stretch,
                    };
                    inputs[option.Key] = comboBox;
                    var row = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,8,*") };
                    var label = new TextBlock { Text = option.Name, VerticalAlignment = VerticalAlignment.Center };
                    Grid.SetColumn(comboBox, 2);
                    row.Children.Add(label);
                    row.Children.Add(comboBox);
                    panel.Children.Add(row);
                }
            }

            var ok = new Button {
                Content = ThemeManager.GetString("button.ok"),
                HorizontalAlignment = HorizontalAlignment.Stretch,
            };
            ok.Click += (_, _) => Confirm();
            var cancel = new Button {
                Content = ThemeManager.GetString("button.cancel"),
                HorizontalAlignment = HorizontalAlignment.Stretch,
            };
            cancel.Click += (_, _) => Close();
            var buttons = new Grid {
                ColumnDefinitions = new ColumnDefinitions("*,8,*"),
                Margin = new Avalonia.Thickness(0, 4, 0, 0),
            };
            Grid.SetColumn(cancel, 2);
            buttons.Children.Add(ok);
            buttons.Children.Add(cancel);
            panel.Children.Add(buttons);

            Content = panel;
        }

        /// <summary>The value chosen for each option, by key.</summary>
        public Dictionary<string, object> Values => options.ToDictionary(
            option => option.Key,
            option => inputs[option.Key] switch {
                CheckBox checkBox => (object)(checkBox.IsChecked == true),
                ComboBox comboBox => comboBox.SelectedItem ?? option.DefaultValue,
                _ => option.DefaultValue,
            });

        void Confirm() {
            Confirmed = true;
            Close();
        }

        protected override void OnKeyDown(KeyEventArgs e) {
            if (e.Key == Key.Escape) {
                e.Handled = true;
                Close();
            } else if (e.Key == Key.Return) {
                e.Handled = true;
                Confirm();
            } else {
                base.OnKeyDown(e);
            }
        }
    }
}
