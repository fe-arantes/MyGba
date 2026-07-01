using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using MyGba.Core.Input;
using MyGba.Infrastructure.Sdl;

namespace MyGba.Windows.Input;

public partial class InputMappingWindow : Window
{
    private readonly SdlKeyMapping _keyMapping;
    private readonly ObservableCollection<BindingRow> _rows = [];
    private BindingRow? _rowAwaitingKey;

    public InputMappingWindow(SdlKeyMapping keyMapping)
    {
        _keyMapping = keyMapping;
        InitializeComponent();
        RowsControl.ItemsSource = _rows;

        foreach (var button in SdlKeyMapping.BindableButtons)
        {
            _rows.Add(new BindingRow(button, DisplayNameFor(button, keyMapping)));
        }

        PreviewKeyDown += OnPreviewKeyDown;
    }

    private void Rebind_Click(object sender, RoutedEventArgs e)
    {
        var button = (GbaButton)((Button)sender).Tag;
        _rowAwaitingKey = _rows.First(r => r.Button == button);
        _rowAwaitingKey.KeyName = "Pressione uma tecla...";
    }

    private void OnPreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
    {
        if (_rowAwaitingKey is null)
        {
            return;
        }

        var scancode = WpfKeyToSdlScancode.Translate(e.Key);
        if (scancode is not null)
        {
            _keyMapping.Rebind(scancode.Value, _rowAwaitingKey.Button);
        }

        foreach (var row in _rows)
        {
            row.KeyName = DisplayNameFor(row.Button, _keyMapping);
        }

        _rowAwaitingKey = null;
        e.Handled = true;
    }

    private static string DisplayNameFor(GbaButton button, SdlKeyMapping mapping)
    {
        var scancode = mapping.GetBinding(button);
        return scancode is null ? "(sem tecla)" : scancode.Value.ToString().Replace("SDL_SCANCODE_", string.Empty);
    }

    private sealed class BindingRow(GbaButton button, string keyName) : INotifyPropertyChanged
    {
        private string _keyName = keyName;

        public GbaButton Button { get; } = button;

        public string ButtonName => Button.ToString();

        public string KeyName
        {
            get => _keyName;
            set
            {
                _keyName = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(KeyName)));
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
    }
}
