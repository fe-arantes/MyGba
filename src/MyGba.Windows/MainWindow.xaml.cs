using System.IO;
using System.Windows;
using Microsoft.Win32;
using MyGba.Core;
using MyGba.Infrastructure.IO;
using MyGba.Infrastructure.Sdl;
using MyGba.Windows.Input;

namespace MyGba.Windows;

public partial class MainWindow : Window
{
    private readonly GbaSystem _system = new();
    private readonly FileRomLoader _romLoader = new();
    private readonly SdlKeyMapping _keyMapping = new();
    private SdlGameWindow? _gameWindow;

    public MainWindow()
    {
        InitializeComponent();
    }

    private void OpenRom_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            Filter = "ROMs de GBA (*.gba)|*.gba|Todos os arquivos (*.*)|*.*",
        };

        if (dialog.ShowDialog(this) != true)
        {
            return;
        }

        try
        {
            var cartridge = _romLoader.Load(dialog.FileName);
            _system.LoadCartridge(cartridge);

            StatusText.Text = "ROM carregada";
            TitleText.Text = $"Título: {cartridge.Title}";
            GameCodeText.Text = $"Código do jogo: {cartridge.GameCode}";
            MakerCodeText.Text = $"Fabricante: {cartridge.MakerCode}";
            SaveTypeText.Text = $"Tipo de save detectado: {cartridge.SaveType}";
            RunMenuItem.IsEnabled = true;
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Não foi possível carregar a ROM:\n{ex.Message}", "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void Run_Click(object sender, RoutedEventArgs e)
    {
        if (_gameWindow is not null)
        {
            return;
        }

        _gameWindow = new SdlGameWindow(_system, _keyMapping);
        _gameWindow.Closed += OnGameWindowClosed;

        var thread = new Thread(() => _gameWindow.Run())
        {
            IsBackground = true,
            Name = "MyGba-SDL",
        };
        thread.Start();

        RunMenuItem.IsEnabled = false;
        StopMenuItem.IsEnabled = true;
    }

    private void Stop_Click(object sender, RoutedEventArgs e) => _gameWindow?.RequestClose();

    private void OnGameWindowClosed()
    {
        Dispatcher.Invoke(() =>
        {
            _gameWindow = null;
            RunMenuItem.IsEnabled = _system.LoadedCartridge is not null;
            StopMenuItem.IsEnabled = false;
        });
    }

    private void InputMapping_Click(object sender, RoutedEventArgs e)
    {
        var window = new InputMappingWindow(_keyMapping) { Owner = this };
        window.ShowDialog();
    }

    private void Exit_Click(object sender, RoutedEventArgs e) => Application.Current.Shutdown();
}
