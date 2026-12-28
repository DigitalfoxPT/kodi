using System.Collections.ObjectModel;
using System.Runtime.InteropServices;
using KodiSeekPreviewGenerator.Core;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Microsoft.Windows.Storage.Pickers;
using Windows.Storage;
using WinRT;
using WinRT.Interop;

namespace KodiSeekPreviewGenerator;

public sealed partial class MainWindow : Window
{
    internal const string AppTitle = "Kodi 21.3 Seek Preview";

    private const int DwmUseImmersiveDarkMode = 20;

    [DllImport("dwmapi.dll", ExactSpelling = true)]
    private static extern int DwmSetWindowAttribute(nint window, int attribute, ref int value, int size);

    private readonly FrameworkElement _rootLayout;
    private readonly TextBox _folderPathBox;
    private readonly Button _browseButton;
    private readonly Button _generateButton;
    private readonly Button _cancelButton;
    private readonly ProgressBar _overallProgress;
    private readonly ProgressBar _currentVideoProgress;
    private readonly TextBlock _generationProgressTextBlock;
    private readonly TextBlock _currentVideoProgressTextBlock;
    private readonly TextBlock _currentVideoPercentTextBlock;
    private readonly InfoBar _statusBar;
    private readonly ListView _logList;

    private CancellationTokenSource? _generationCancellation;
    private bool _initialAnalysisStarted;
    private bool _closeAfterCancellation;
    private AppSettings.SettingsDocument _settings = AppSettings.Load();

    public ObservableCollection<string> LogMessages { get; } = [];

    public MainWindow()
    {
        Title = AppTitle;

        var layout = new StackPanel { Spacing = 14 };
        var header = new Grid { ColumnSpacing = 16 };
        header.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        header.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

        header.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        header.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        header.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        var themeButton = CreateThemeButton();
        Grid.SetColumn(themeButton, 2);
        header.Children.Add(themeButton);

        var logoContainer = CreateLogo(62);
        header.Children.Add(logoContainer);

        var heading = new StackPanel
        {
            Spacing = 4,
            VerticalAlignment = VerticalAlignment.Center,
        };
        var title = new TextBlock
        {
            Text = AppTitle,
            TextWrapping = TextWrapping.Wrap,
            FontSize = 28,
            FontWeight = Microsoft.UI.Text.FontWeights.SemiBold,
        };
        AutomationProperties.SetHeadingLevel(title, AutomationHeadingLevel.Level1);
        heading.Children.Add(title);
        heading.Children.Add(new TextBlock
        {
            Text = "Gere imagens de pré-visualização de 10 em 10 segundos para o Kodi.",
            TextWrapping = TextWrapping.Wrap,
        });
        Grid.SetColumn(heading, 1);
        header.Children.Add(heading);
        layout.Children.Add(header);

        var folderContent = new StackPanel { Spacing = 12 };
        folderContent.Children.Add(CreateSectionLabel("Biblioteca de vídeos"));
        folderContent.Children.Add(new TextBlock
        {
            Text = "Selecione a pasta principal. Todas as subpastas serão analisadas.",
            TextWrapping = TextWrapping.Wrap,
        });

        _folderPathBox = new TextBox
        {
            Header = "Pasta selecionada",
            PlaceholderText = "Nenhuma pasta selecionada",
            IsReadOnly = true,
        };
        folderContent.Children.Add(_folderPathBox);

        var buttonPanel = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 10,
        };
        _browseButton = CreateButton("Escolher pasta", "\uE8B7");
        _generateButton = CreateButton("Analisar e gerar previews", "\uE768", primary: true);
        _cancelButton = CreateButton("Cancelar", "\uE711");
        _cancelButton.IsEnabled = false;
        _browseButton.AccessKey = "P";
        _generateButton.AccessKey = "G";
        _cancelButton.AccessKey = "C";
        buttonPanel.Children.Add(_browseButton);
        buttonPanel.Children.Add(_generateButton);
        buttonPanel.Children.Add(_cancelButton);
        folderContent.Children.Add(buttonPanel);
        layout.Children.Add(CreateCard(folderContent));

        var progressContent = new StackPanel { Spacing = 10 };
        progressContent.Children.Add(CreateSectionLabel("Progresso"));
        var overallHeader = new Grid();
        overallHeader.ColumnDefinitions.Add(
            new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        overallHeader.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        overallHeader.Children.Add(new TextBlock
        {
            Text = "Total de vídeos",
            FontWeight = Microsoft.UI.Text.FontWeights.SemiBold,
        });
        _generationProgressTextBlock = new TextBlock
        {
            Text = "0 / 0",
        };
        Grid.SetColumn(_generationProgressTextBlock, 1);
        overallHeader.Children.Add(_generationProgressTextBlock);
        progressContent.Children.Add(overallHeader);

        _overallProgress = new ProgressBar();
        AutomationProperties.SetName(_overallProgress, "Progresso da biblioteca");
        progressContent.Children.Add(_overallProgress);

        var currentVideoHeader = new Grid { Margin = new Thickness(0, 6, 0, 0) };
        currentVideoHeader.ColumnDefinitions.Add(
            new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        currentVideoHeader.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        _currentVideoProgressTextBlock = new TextBlock
        {
            Text = "Nenhum vídeo em processamento",
            TextTrimming = TextTrimming.CharacterEllipsis,
        };
        currentVideoHeader.Children.Add(_currentVideoProgressTextBlock);
        _currentVideoPercentTextBlock = new TextBlock
        {
            Text = "—",
            FontWeight = Microsoft.UI.Text.FontWeights.SemiBold,
            Margin = new Thickness(16, 0, 0, 0),
        };
        Grid.SetColumn(_currentVideoPercentTextBlock, 1);
        currentVideoHeader.Children.Add(_currentVideoPercentTextBlock);
        progressContent.Children.Add(currentVideoHeader);

        _currentVideoProgress = new ProgressBar();
        AutomationProperties.SetName(_currentVideoProgress, "Progresso do vídeo atual");
        progressContent.Children.Add(_currentVideoProgress);
        var progressCard = CreateCard(progressContent);
        progressCard.Margin = new Thickness(0, 6, 0, 6);
        layout.Children.Add(progressCard);

        _statusBar = new InfoBar
        {
            IsClosable = false,
            IsOpen = true,
            Title = "Pronto",
            Message = "Selecione a pasta e inicie a análise.",
        };
        progressContent.Children.Add(_statusBar);

        var logContent = new StackPanel { Spacing = 10 };
        logContent.Children.Add(CreateSectionLabel("Atividade"));

        var emptyLog = new TextBlock { Text = "A atividade aparece aqui quando iniciar a análise.", TextWrapping = TextWrapping.Wrap };
        logContent.Children.Add(emptyLog);
        _logList = new ListView
        {
            MaxHeight = 200,
            MinHeight = 48,
            SelectionMode = ListViewSelectionMode.None,
        };
        AutomationProperties.SetName(_logList, "Registo de atividade");
        logContent.Children.Add(_logList);
        _logList.Visibility = Visibility.Collapsed;
        LogMessages.CollectionChanged += (_, change) =>
        {
            if (change.Action == System.Collections.Specialized.NotifyCollectionChangedAction.Reset)
                _logList.Items.Clear();
            else if (change.Action == System.Collections.Specialized.NotifyCollectionChangedAction.Add)
                _logList.Items.Add(LogMessages[^1]);
            else if (change.Action == System.Collections.Specialized.NotifyCollectionChangedAction.Remove)
                _logList.Items.RemoveAt(change.OldStartingIndex);
            emptyLog.Visibility = LogMessages.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
            _logList.Visibility = LogMessages.Count == 0 ? Visibility.Collapsed : Visibility.Visible;
        };
        layout.Children.Add(CreateCard(logContent));

        var page = new Grid
        {
            Padding = new Thickness(32, 28, 32, 36),
            MaxWidth = 1440,
            HorizontalAlignment = HorizontalAlignment.Center,
        };
        page.SizeChanged += (_, args) =>
        {
            bool compact = args.NewSize.Width < 640;
            page.Padding = compact ? new Thickness(16) : new Thickness(32, 28, 32, 36);
            Grid.SetRow(themeButton, compact ? 1 : 0);
            Grid.SetColumn(themeButton, compact ? 0 : 2);
            Grid.SetColumnSpan(themeButton, compact ? 3 : 1);
            themeButton.Margin = compact ? new Thickness(0, 12, 0, 0) : new Thickness(0);
            buttonPanel.Orientation = compact ? Orientation.Vertical : Orientation.Horizontal;
        };
        page.Children.Add(layout);
        var scroller = new ScrollViewer
        {
            Content = page,
            HorizontalContentAlignment = HorizontalAlignment.Stretch,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
        };
        scroller.SizeChanged += (_, e) => page.Width = Math.Max(0, e.NewSize.Width - 16);
        var surface = new Grid { Style = Application.Current.Resources["PreviewSurface"].As<Style>() };
        surface.Children.Add(scroller);
        _rootLayout = surface;
        surface.RequestedTheme = SelectedTheme;
        surface.ActualThemeChanged += (_, _) => ApplyTitleBarTheme();
        surface.Loaded += (_, _) => ApplyTitleBarTheme();
        Content = _rootLayout;

        _rootLayout.Loaded += RootLayout_Loaded;
        _browseButton.Click += BrowseButton_Click;
        _generateButton.Click += GenerateButton_Click;
        _cancelButton.Click += CancelButton_Click;
        AppWindow.Closing += (_, args) =>
        {
            if (_generationCancellation is null)
                return;

            // Let the generator stop FFmpeg and remove partial files before exiting.
            args.Cancel = true;
            _closeAfterCancellation = true;
            _generationCancellation.Cancel();
        };

        string? lastFolder = _settings.LastFolder;
        if (!string.IsNullOrWhiteSpace(lastFolder) && Directory.Exists(lastFolder))
            _folderPathBox.Text = lastFolder;
    }

    private ElementTheme SelectedTheme => _settings.Theme switch
    {
        "Light" => ElementTheme.Light,
        "Dark" => ElementTheme.Dark,
        _ => ElementTheme.Default,
    };

    private DropDownButton CreateThemeButton()
    {
        var menu = new MenuFlyout();
        var label = new TextBlock { VerticalAlignment = VerticalAlignment.Center };
        var content = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
        content.Children.Add(new FontIcon { Glyph = "\uE790", FontSize = 16 });
        content.Children.Add(label);
        var button = new DropDownButton
        {
            Content = content,
            Flyout = menu,
            MinHeight = 36,
            VerticalAlignment = VerticalAlignment.Center,
            HorizontalAlignment = HorizontalAlignment.Left,
        };
        ToolTipService.SetToolTip(button, "Escolher tema");

        void UpdateLabel(string name)
        {
            label.Text = $"Tema · {name}";
            AutomationProperties.SetName(button, $"Tema · {name}");
        }

        void AddOption(string name, ElementTheme theme)
        {
            var item = new RadioMenuFlyoutItem
            {
                Text = name,
                GroupName = "Appearance",
                IsChecked = theme == SelectedTheme,
            };
            if (item.IsChecked)
                UpdateLabel(name);
            item.Click += (_, _) =>
            {
                _settings = _settings with { Theme = theme.ToString() };
                _rootLayout.RequestedTheme = theme;
                UpdateLabel(name);
                SaveSettings();
            };
            menu.Items.Add(item);
        }

        AddOption("Sistema", ElementTheme.Default);
        AddOption("Claro", ElementTheme.Light);
        AddOption("Escuro", ElementTheme.Dark);
        return button;
    }

    private void SaveSettings()
    {
        try
        {
            AppSettings.Save(_settings);
        }
        catch (Exception exception)
        {
            SetStatus(InfoBarSeverity.Warning, "Não foi possível guardar as preferências", exception.Message);
        }
    }

    public void ApplyWindowChrome()
    {
        ApplyTitleBarTheme();

        string iconPath = Path.Combine(AppContext.BaseDirectory, "Assets", "KodiSeekPreviewGenerator.ico");
        if (File.Exists(iconPath))
            AppWindow.SetIcon(iconPath);
    }

    private void ApplyTitleBarTheme()
    {
        int honorDarkMode = _rootLayout.ActualTheme == ElementTheme.Dark ? 1 : 0;
        _ = DwmSetWindowAttribute(WindowNative.GetWindowHandle(this),
            DwmUseImmersiveDarkMode, ref honorDarkMode, sizeof(int));
    }

    private static Image CreateLogo(double size)
    {
        var logo = new Image
        {
            Width = size,
            Height = size,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            Stretch = Stretch.Uniform,
            IsHitTestVisible = false,
        };
        logo.Loaded += Logo_Loaded;
        return logo;
    }

    private static async void Logo_Loaded(object sender, RoutedEventArgs e)
    {
        if (sender is not Image logo)
            return;

        logo.Loaded -= Logo_Loaded;
        string logoPath = Path.Combine(
            AppContext.BaseDirectory,
            "Assets",
            "KodiSeekPreviewGenerator.png");
        if (!File.Exists(logoPath))
            return;

        StorageFile logoFile = await StorageFile.GetFileFromPathAsync(logoPath);
        using var logoStream = await logoFile.OpenAsync(FileAccessMode.Read);
        double rasterizationScale = logo.XamlRoot?.RasterizationScale ?? 1.0;
        int decodePixelSize = Math.Max(
            1,
            (int)Math.Ceiling(logo.ActualWidth * rasterizationScale));
        var bitmap = new BitmapImage
        {
            DecodePixelType = DecodePixelType.Physical,
            DecodePixelWidth = decodePixelSize,
            DecodePixelHeight = decodePixelSize,
        };
        await bitmap.SetSourceAsync(logoStream);
        logo.Source = bitmap;
    }

    private static Button CreateButton(string text, string glyph, bool primary = false)
    {
        var content = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 8,
        };
        content.Children.Add(new FontIcon { Glyph = glyph, FontSize = 16 });
        content.Children.Add(new TextBlock
        {
            Text = text,
            VerticalAlignment = VerticalAlignment.Center,
        });

        var button = new Button();
        if (primary)
            button.Style = Application.Current.Resources["AccentButtonStyle"].As<Style>();
        button.Content = content;
        button.MinHeight = 36;
        AutomationProperties.SetName(button, text);
        return button;
    }

    private static Border CreateCard(UIElement child)
    {
        var card = new Border { Style = Application.Current.Resources["PreviewCard"].As<Style>() };
        card.Child = child;
        return card;
    }

    private static TextBlock CreateSectionLabel(string text)
    {
        var heading = new TextBlock
        {
            Text = text,
            FontSize = 16,
            FontWeight = Microsoft.UI.Text.FontWeights.SemiBold,
        };
        AutomationProperties.SetHeadingLevel(heading, AutomationHeadingLevel.Level2);
        return heading;
    }

    private async void RootLayout_Loaded(object sender, RoutedEventArgs e)
    {
        if (_initialAnalysisStarted)
            return;

        _initialAnalysisStarted = true;
        if (Directory.Exists(_folderPathBox.Text.Trim()))
            await GeneratePreviewsAsync();
    }

    private async void BrowseButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var picker = new FolderPicker(AppWindow.Id);
            PickFolderResult? folder = await picker.PickSingleFolderAsync();
            if (folder is null)
                return;

            _folderPathBox.Text = folder.Path;
            _settings = _settings with { LastFolder = folder.Path };
            SaveSettings();
        }
        catch (Exception exception)
        {
            SetStatus(InfoBarSeverity.Error, "Não foi possível escolher a pasta", exception.Message);
        }
    }

    private async void GenerateButton_Click(object sender, RoutedEventArgs e)
    {
        await GeneratePreviewsAsync();
    }

    private async Task GeneratePreviewsAsync()
    {
        string rootFolder = _folderPathBox.Text.Trim();
        if (!Directory.Exists(rootFolder))
        {
            SetStatus(InfoBarSeverity.Warning, "Falta a pasta",
                "Escolha primeiro uma pasta principal válida.");
            return;
        }

        SetBusy(true);
        LogMessages.Clear();
        _generationProgressTextBlock.Text = "0 / 0";
        _overallProgress.Value = 0;
        _overallProgress.IsIndeterminate = true;
        _currentVideoProgress.Value = 0;
        SetStatus(InfoBarSeverity.Informational, "A trabalhar", "A analisar a biblioteca de vídeos.");
        _currentVideoProgressTextBlock.Text = "A preparar a análise…";
        _currentVideoPercentTextBlock.Text = "—";
        _generationCancellation = new CancellationTokenSource();

        try
        {
            string ffmpegPath = PreviewGenerator.FindFfmpeg();
            var generator = new PreviewGenerator(ffmpegPath);
            var progress = new Progress<GenerationProgress>(update =>
            {
                _generationProgressTextBlock.Text = $"{update.Completed} / {update.Total}";
                _overallProgress.IsIndeterminate = false;
                _overallProgress.Value = 100.0 * update.Completed / Math.Max(1, update.Total);
                if (update.CurrentVideoPercent is int percent)
                {
                    string videoName = update.CurrentVideo is null
                        ? "—"
                        : Path.GetFileName(update.CurrentVideo);
                    _currentVideoProgressTextBlock.Text = videoName;
                    _currentVideoPercentTextBlock.Text = $"{percent}%";
                    _currentVideoProgress.Value = percent;
                    return;
                }

                LogMessages.Add(update.Message);
                if (LogMessages.Count > 2_000)
                    LogMessages.RemoveAt(0);
                if (LogMessages.Count > 0)
                    _logList.ScrollIntoView(LogMessages[^1]);
            });

            GenerationSummary summary = await generator.GenerateAsync(
                rootFolder,
                progress,
                _generationCancellation.Token);

            InfoBarSeverity severity = summary.Failed == 0
                ? InfoBarSeverity.Success
                : InfoBarSeverity.Warning;
            _overallProgress.Value = 100;
            _currentVideoProgressTextBlock.Text = "Análise concluída";
            _currentVideoPercentTextBlock.Text = "100%";
            _currentVideoProgress.Value = 100;
            SetStatus(severity, "Concluído",
                $"{summary.VideosFound} vídeo(s): {summary.Generated} criado(s), " +
                $"{summary.Skipped} já existente(s), {summary.Failed} erro(s).");
        }
        catch (OperationCanceledException)
        {
            SetStatus(InfoBarSeverity.Warning, "Cancelado",
                "A operação foi cancelada. Nenhum ficheiro incompleto foi mantido.");
        }
        catch (Exception exception)
        {
            SetStatus(InfoBarSeverity.Error, "Não foi possível gerar os previews", exception.Message);
            LogMessages.Add("ERRO: " + exception);
        }
        finally
        {
            _generationCancellation.Dispose();
            _generationCancellation = null;
            _overallProgress.IsIndeterminate = false;
            SetBusy(false);
            if (_closeAfterCancellation)
                DispatcherQueue.TryEnqueue(() => Close());
        }
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        _cancelButton.IsEnabled = false;
        _generationCancellation?.Cancel();
    }

    private void SetBusy(bool busy)
    {
        _browseButton.IsEnabled = !busy;
        _generateButton.IsEnabled = !busy;
        _cancelButton.IsEnabled = busy;
    }

    private void SetStatus(InfoBarSeverity severity, string title, string message)
    {
        _statusBar.IsOpen = false;
        _statusBar.Severity = severity;
        _statusBar.Title = title;
        _statusBar.Message = message;
        _statusBar.IsOpen = true;
    }
}
