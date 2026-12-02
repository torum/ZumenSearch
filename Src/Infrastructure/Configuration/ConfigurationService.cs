using System.Globalization;
using System.Xml;
using System.Xml.Linq;
using ZumenSearch.Application.Configuration;
using ZumenSearch.Infrastructure.Configuration.Contracts;

#pragma warning disable IDE0079 // Remove unnecessary suppression
#pragma warning disable IDE0290 // Use primary constructor

namespace ZumenSearch.Infrastructure.Configuration;

/*
 * WinUI3/AvaloniaUI does not provide a way to get the restore bounds of a window like WPF does when it is maximized or minimized.
 * So, we need to manually track the restore bounds of the window when it is in the restored state.
 * AppWindow_Changed(WinUI3)/Window_PositionChanged(AvaloniaUI) and Window_SizeChanged event handlers are called when the window state changes, such as when the window is maximized, minimized, or restored.
 * Make sure to update the restore bounds when the window is in the restored state.
 * Also, use Window_Activated event handler to update the restore bounds when the window is activated, because sometimes the window state change events are not fired when the window is activated.
 * This way, even if the window is closed while maximized or minimized, we can still save the restore bounds to the configuration file.
    _winRestoreHeight = sender.Size.Height;
    _winRestoreWidth = sender.Size.Width;
    _winRestoreTop = sender.Position.Y;
    _winRestoreLeft = sender.Position.X;
 */

public sealed class ConfigurationService : IConfigurationService
{
    private bool _isInitialized;
    private bool _isConfigLoaded;
    private string? _configFilePath = string.Empty;
    private XDocument? _xdoc;
    private readonly Action<string, string> _appendErrorLog;

    public ConfigurationService(Action<string, string> appendErrorLog)
    {
        ArgumentNullException.ThrowIfNull(appendErrorLog);
        _appendErrorLog = appendErrorLog;

        _isConfigLoaded = false;
        CurrentAppSettings = new ZumenSearch.Application.Configuration.AppSettings();
    }

    public ZumenSearch.Application.Configuration.AppSettings CurrentAppSettings { get; private set; }
    public string ConfigFilePath => _configFilePath ?? string.Empty;

    public void Initialize(string configFilePath)
    {
        _configFilePath = configFilePath;
        _isConfigLoaded = false;
        CurrentAppSettings = new ZumenSearch.Application.Configuration.AppSettings();
        _xdoc = null;
        _isInitialized = true;

        var folderPath = Path.GetDirectoryName(configFilePath);
        if (folderPath is not null)
        {
            System.IO.Directory.CreateDirectory(folderPath);
        }
        else
        {
            throw new InvalidOperationException("Invalid configuration file path.");
        }
    }

    public async Task<ZumenSearch.Application.Configuration.AppSettings> LoadAppSettingsAsync()
    {
        if (!_isInitialized)
        {
            throw new InvalidOperationException("ConfigurationService is not initialized.");
        }

        var config = new ZumenSearch.Application.Configuration.AppSettings();

        if (_isConfigLoaded)
        {
            Debug.WriteLine("LoadAppSettingsAsync() - Already loaded, returning current AppSettings.");
            return CurrentAppSettings ?? config;
        }

        if (string.IsNullOrEmpty(_configFilePath))
        {
            throw new InvalidOperationException("Configuration file path is not set.");
        }
        if (!System.IO.File.Exists(_configFilePath))
        {
            Debug.WriteLine($"Configuration file not found: {_configFilePath}");
            // Set _isConfigLoaded to true so that SaveConfigurationAsync() can create the file with default settings.
            _isConfigLoaded = true;
            return config;
        }

        Debug.WriteLine($"ConfigurationService LoadConfigurationAsync(): {_configFilePath}");

        try
        {
            _xdoc = XDocument.Load(_configFilePath);
            if (_xdoc.Root is null)
            {
                return config;
            }

            #region == Main Window setting ==
            
            // Main Window element
            var mainWindow = _xdoc.Root.Element("MainWindow");
            if (mainWindow is not null)
            {
                int wY = 24;
                int wX = 24;

                // Window sizes
                var hoge = mainWindow.Attribute("top");
                if (hoge is not null)
                {
                    if (Int32.TryParse(hoge.Value, out wY))
                    {
                        config.MainWindow.Top = wY;
                    }
                }

                hoge = mainWindow.Attribute("left");
                if (hoge is not null)
                {
                    if (Int32.TryParse(hoge.Value, out wX))
                    {
                        config.MainWindow.Left = wX;
                    }
                }

                hoge = mainWindow.Attribute("height");
                if (hoge is not null)
                {
                    if (!string.IsNullOrEmpty(hoge.Value))
                    {
                        config.MainWindow.Height = Int32.Parse(hoge.Value, CultureInfo.InvariantCulture);
                    }
                }

                hoge = mainWindow.Attribute("width");
                if (hoge is not null)
                {
                    if (!string.IsNullOrEmpty(hoge.Value))
                    {
                        config.MainWindow.Width = Int32.Parse(hoge.Value, CultureInfo.InvariantCulture);
                    }
                }

                // Restore window sizes
                hoge = mainWindow.Attribute("restoreTop");
                if (hoge is not null)
                {
                    if (Int32.TryParse(hoge.Value, out wY))
                    {
                        config.MainWindow.RestoreTop = wY;
                    }
                }

                hoge = mainWindow.Attribute("restoreLeft");
                if (hoge is not null)
                {
                    if (Int32.TryParse(hoge.Value, out wX))
                    {
                        config.MainWindow.RestoreLeft = wX;
                    }
                }

                hoge = mainWindow.Attribute("restoreHeight");
                if (hoge is not null)
                {
                    if (!string.IsNullOrEmpty(hoge.Value))
                    {
                        config.MainWindow.RestoreHeight = Int32.Parse(hoge.Value, CultureInfo.InvariantCulture);
                    }
                }

                hoge = mainWindow.Attribute("restoreWidth");
                if (hoge is not null)
                {
                    if (!string.IsNullOrEmpty(hoge.Value))
                    {
                        config.MainWindow.RestoreWidth = Int32.Parse(hoge.Value, CultureInfo.InvariantCulture);
                    }
                }

                // Window state
                hoge = mainWindow.Attribute("state");
                if (hoge is not null)
                {
                    if (hoge.Value == "Maximized")
                    {
                        // TODO: Since there is no restorebounds in AvaloniaUI or WinUI3.....
                        config.MainWindow.WindowState = WindowStateOption.Maximized;
                    }
                    else if (hoge.Value == "Normal")
                    {
                        config.MainWindow.WindowState = WindowStateOption.Restored;
                    }
                    else if (hoge.Value == "Minimized")
                    {
                        // Ignore minimized state, and restore to normal state.
                        config.MainWindow.WindowState = WindowStateOption.Restored;
                    }
                }

                #region == Layout ==


                #endregion

            }

            #endregion

            #region == RentResidentialEditorWindow setting ==

            // Sub Window element
            var subWindow = _xdoc.Root.Element("RentResidentialEditorWindow");
            if (subWindow is not null)
            {
                int wY = 24;
                int wX = 24;

                // Window sizes
                var hoge = subWindow.Attribute("top");
                if (hoge is not null)
                {
                    if (Int32.TryParse(hoge.Value, out wY))
                    {
                        config.RentResidentialEditorWindow.Top = wY;
                    }
                }

                hoge = subWindow.Attribute("left");
                if (hoge is not null)
                {
                    if (Int32.TryParse(hoge.Value, out wX))
                    {
                        config.RentResidentialEditorWindow.Left = wX;
                    }
                }

                hoge = subWindow.Attribute("height");
                if (hoge is not null)
                {
                    if (!string.IsNullOrEmpty(hoge.Value))
                    {
                        config.RentResidentialEditorWindow.Height = Int32.Parse(hoge.Value, CultureInfo.InvariantCulture);
                    }
                }

                hoge = subWindow.Attribute("width");
                if (hoge is not null)
                {
                    if (!string.IsNullOrEmpty(hoge.Value))
                    {
                        config.RentResidentialEditorWindow.Width = Int32.Parse(hoge.Value, CultureInfo.InvariantCulture);
                    }
                }

                // Restore window sizes
                hoge = subWindow.Attribute("restoreTop");
                if (hoge is not null)
                {
                    if (Int32.TryParse(hoge.Value, out wY))
                    {
                        config.RentResidentialEditorWindow.RestoreTop = wY;
                    }
                }

                hoge = subWindow.Attribute("restoreLeft");
                if (hoge is not null)
                {
                    if (Int32.TryParse(hoge.Value, out wX))
                    {
                        config.RentResidentialEditorWindow.RestoreLeft = wX;
                    }
                }

                hoge = subWindow.Attribute("restoreHeight");
                if (hoge is not null)
                {
                    if (!string.IsNullOrEmpty(hoge.Value))
                    {
                        config.RentResidentialEditorWindow.RestoreHeight = Int32.Parse(hoge.Value, CultureInfo.InvariantCulture);
                    }
                }

                hoge = subWindow.Attribute("restoreWidth");
                if (hoge is not null)
                {
                    if (!string.IsNullOrEmpty(hoge.Value))
                    {
                        config.RentResidentialEditorWindow.RestoreWidth = Int32.Parse(hoge.Value, CultureInfo.InvariantCulture);
                    }
                }

                // Window state
                hoge = subWindow.Attribute("state");
                if (hoge is not null)
                {
                    if (hoge.Value == "Maximized")
                    {
                        // TODO: Since there is no restorebounds in AvaloniaUI or WinUI3.....
                        config.RentResidentialEditorWindow.WindowState = WindowStateOption.Maximized;
                    }
                    else if (hoge.Value == "Normal")
                    {
                        config.RentResidentialEditorWindow.WindowState = WindowStateOption.Restored;
                    }
                    else if (hoge.Value == "Minimized")
                    {
                        // Ignore minimized state, and restore to normal state.
                        config.RentResidentialEditorWindow.WindowState = WindowStateOption.Restored;
                    }
                }

                #region == Layout ==


                #endregion

            }

            #endregion

            #region == RentResidentialListingEditorWindow setting ==

            // Sub Window element
            subWindow = _xdoc.Root.Element("RentResidentialListingEditorWindow");
            if (subWindow is not null)
            {
                int wY = 24;
                int wX = 24;

                // Window sizes
                var hoge = subWindow.Attribute("top");
                if (hoge is not null)
                {
                    if (Int32.TryParse(hoge.Value, out wY))
                    {
                        config.RentResidentialListingEditorWindow.Top = wY;
                    }
                }

                hoge = subWindow.Attribute("left");
                if (hoge is not null)
                {
                    if (Int32.TryParse(hoge.Value, out wX))
                    {
                        config.RentResidentialListingEditorWindow.Left = wX;
                    }
                }

                hoge = subWindow.Attribute("height");
                if (hoge is not null)
                {
                    if (!string.IsNullOrEmpty(hoge.Value))
                    {
                        config.RentResidentialListingEditorWindow.Height = Int32.Parse(hoge.Value, CultureInfo.InvariantCulture);
                    }
                }

                hoge = subWindow.Attribute("width");
                if (hoge is not null)
                {
                    if (!string.IsNullOrEmpty(hoge.Value))
                    {
                        config.RentResidentialListingEditorWindow.Width = Int32.Parse(hoge.Value, CultureInfo.InvariantCulture);
                    }
                }

                // Restore window sizes
                hoge = subWindow.Attribute("restoreTop");
                if (hoge is not null)
                {
                    if (Int32.TryParse(hoge.Value, out wY))
                    {
                        config.RentResidentialListingEditorWindow.RestoreTop = wY;
                    }
                }

                hoge = subWindow.Attribute("restoreLeft");
                if (hoge is not null)
                {
                    if (Int32.TryParse(hoge.Value, out wX))
                    {
                        config.RentResidentialListingEditorWindow.RestoreLeft = wX;
                    }
                }

                hoge = subWindow.Attribute("restoreHeight");
                if (hoge is not null)
                {
                    if (!string.IsNullOrEmpty(hoge.Value))
                    {
                        config.RentResidentialListingEditorWindow.RestoreHeight = Int32.Parse(hoge.Value, CultureInfo.InvariantCulture);
                    }
                }

                hoge = subWindow.Attribute("restoreWidth");
                if (hoge is not null)
                {
                    if (!string.IsNullOrEmpty(hoge.Value))
                    {
                        config.RentResidentialListingEditorWindow.RestoreWidth = Int32.Parse(hoge.Value, CultureInfo.InvariantCulture);
                    }
                }

                // Window state
                hoge = subWindow.Attribute("state");
                if (hoge is not null)
                {
                    if (hoge.Value == "Maximized")
                    {
                        // TODO: Since there is no restorebounds in AvaloniaUI or WinUI3.....
                        config.RentResidentialListingEditorWindow.WindowState = WindowStateOption.Maximized;
                    }
                    else if (hoge.Value == "Normal")
                    {
                        config.RentResidentialListingEditorWindow.WindowState = WindowStateOption.Restored;
                    }
                    else if (hoge.Value == "Minimized")
                    {
                        // Ignore minimized state, and restore to normal state.
                        config.RentResidentialListingEditorWindow.WindowState = WindowStateOption.Restored;
                    }
                }

                #region == Layout ==


                #endregion

            }

            #endregion

            #region == RentCommercialEditorWindow setting ==

            // Sub Window element
            subWindow = _xdoc.Root.Element("RentCommercialEditorWindow");
            if (subWindow is not null)
            {
                int wY = 24;
                int wX = 24;

                // Window sizes
                var hoge = subWindow.Attribute("top");
                if (hoge is not null)
                {
                    if (Int32.TryParse(hoge.Value, out wY))
                    {
                        config.RentCommercialEditorWindow.Top = wY;
                    }
                }

                hoge = subWindow.Attribute("left");
                if (hoge is not null)
                {
                    if (Int32.TryParse(hoge.Value, out wX))
                    {
                        config.RentCommercialEditorWindow.Left = wX;
                    }
                }

                hoge = subWindow.Attribute("height");
                if (hoge is not null)
                {
                    if (!string.IsNullOrEmpty(hoge.Value))
                    {
                        config.RentCommercialEditorWindow.Height = Int32.Parse(hoge.Value, CultureInfo.InvariantCulture);
                    }
                }

                hoge = subWindow.Attribute("width");
                if (hoge is not null)
                {
                    if (!string.IsNullOrEmpty(hoge.Value))
                    {
                        config.RentCommercialEditorWindow.Width = Int32.Parse(hoge.Value, CultureInfo.InvariantCulture);
                    }
                }

                // Restore window sizes
                hoge = subWindow.Attribute("restoreTop");
                if (hoge is not null)
                {
                    if (Int32.TryParse(hoge.Value, out wY))
                    {
                        config.RentCommercialEditorWindow.RestoreTop = wY;
                    }
                }

                hoge = subWindow.Attribute("restoreLeft");
                if (hoge is not null)
                {
                    if (Int32.TryParse(hoge.Value, out wX))
                    {
                        config.RentCommercialEditorWindow.RestoreLeft = wX;
                    }
                }

                hoge = subWindow.Attribute("restoreHeight");
                if (hoge is not null)
                {
                    if (!string.IsNullOrEmpty(hoge.Value))
                    {
                        config.RentCommercialEditorWindow.RestoreHeight = Int32.Parse(hoge.Value, CultureInfo.InvariantCulture);
                    }
                }

                hoge = subWindow.Attribute("restoreWidth");
                if (hoge is not null)
                {
                    if (!string.IsNullOrEmpty(hoge.Value))
                    {
                        config.RentCommercialEditorWindow.RestoreWidth = Int32.Parse(hoge.Value, CultureInfo.InvariantCulture);
                    }
                }

                // Window state
                hoge = subWindow.Attribute("state");
                if (hoge is not null)
                {
                    if (hoge.Value == "Maximized")
                    {
                        // TODO: Since there is no restorebounds in AvaloniaUI or WinUI3.....
                        config.RentCommercialEditorWindow.WindowState = WindowStateOption.Maximized;
                    }
                    else if (hoge.Value == "Normal")
                    {
                        config.RentCommercialEditorWindow.WindowState = WindowStateOption.Restored;
                    }
                    else if (hoge.Value == "Minimized")
                    {
                        // Ignore minimized state, and restore to normal state.
                        config.RentCommercialEditorWindow.WindowState = WindowStateOption.Restored;
                    }
                }

                #region == Layout ==


                #endregion

            }

            #endregion

            #region == RentCommercialListingEditorWindow setting ==

            // Sub Window element
            subWindow = _xdoc.Root.Element("RentCommercialListingEditorWindow");
            if (subWindow is not null)
            {
                int wY = 24;
                int wX = 24;

                // Window sizes
                var hoge = subWindow.Attribute("top");
                if (hoge is not null)
                {
                    if (Int32.TryParse(hoge.Value, out wY))
                    {
                        config.RentCommercialListingEditorWindow.Top = wY;
                    }
                }

                hoge = subWindow.Attribute("left");
                if (hoge is not null)
                {
                    if (Int32.TryParse(hoge.Value, out wX))
                    {
                        config.RentCommercialListingEditorWindow.Left = wX;
                    }
                }

                hoge = subWindow.Attribute("height");
                if (hoge is not null)
                {
                    if (!string.IsNullOrEmpty(hoge.Value))
                    {
                        config.RentCommercialListingEditorWindow.Height = Int32.Parse(hoge.Value, CultureInfo.InvariantCulture);
                    }
                }

                hoge = subWindow.Attribute("width");
                if (hoge is not null)
                {
                    if (!string.IsNullOrEmpty(hoge.Value))
                    {
                        config.RentCommercialListingEditorWindow.Width = Int32.Parse(hoge.Value, CultureInfo.InvariantCulture);
                    }
                }

                // Restore window sizes
                hoge = subWindow.Attribute("restoreTop");
                if (hoge is not null)
                {
                    if (Int32.TryParse(hoge.Value, out wY))
                    {
                        config.RentCommercialListingEditorWindow.RestoreTop = wY;
                    }
                }

                hoge = subWindow.Attribute("restoreLeft");
                if (hoge is not null)
                {
                    if (Int32.TryParse(hoge.Value, out wX))
                    {
                        config.RentCommercialListingEditorWindow.RestoreLeft = wX;
                    }
                }

                hoge = subWindow.Attribute("restoreHeight");
                if (hoge is not null)
                {
                    if (!string.IsNullOrEmpty(hoge.Value))
                    {
                        config.RentCommercialListingEditorWindow.RestoreHeight = Int32.Parse(hoge.Value, CultureInfo.InvariantCulture);
                    }
                }

                hoge = subWindow.Attribute("restoreWidth");
                if (hoge is not null)
                {
                    if (!string.IsNullOrEmpty(hoge.Value))
                    {
                        config.RentCommercialListingEditorWindow.RestoreWidth = Int32.Parse(hoge.Value, CultureInfo.InvariantCulture);
                    }
                }

                // Window state
                hoge = subWindow.Attribute("state");
                if (hoge is not null)
                {
                    if (hoge.Value == "Maximized")
                    {
                        // TODO: Since there is no restorebounds in AvaloniaUI or WinUI3.....
                        config.RentCommercialListingEditorWindow.WindowState = WindowStateOption.Maximized;
                    }
                    else if (hoge.Value == "Normal")
                    {
                        config.RentCommercialListingEditorWindow.WindowState = WindowStateOption.Restored;
                    }
                    else if (hoge.Value == "Minimized")
                    {
                        // Ignore minimized state, and restore to normal state.
                        config.RentCommercialListingEditorWindow.WindowState = WindowStateOption.Restored;
                    }
                }

                #region == Layout ==


                #endregion

            }

            #endregion

            #region == RentParkingEditorWindow setting ==

            // Sub Window element
            subWindow = _xdoc.Root.Element("RentParkingEditorWindow");
            if (subWindow is not null)
            {
                int wY = 24;
                int wX = 24;

                // Window sizes
                var hoge = subWindow.Attribute("top");
                if (hoge is not null)
                {
                    if (Int32.TryParse(hoge.Value, out wY))
                    {
                        config.RentParkingEditorWindow.Top = wY;
                    }
                }

                hoge = subWindow.Attribute("left");
                if (hoge is not null)
                {
                    if (Int32.TryParse(hoge.Value, out wX))
                    {
                        config.RentParkingEditorWindow.Left = wX;
                    }
                }

                hoge = subWindow.Attribute("height");
                if (hoge is not null)
                {
                    if (!string.IsNullOrEmpty(hoge.Value))
                    {
                        config.RentParkingEditorWindow.Height = Int32.Parse(hoge.Value, CultureInfo.InvariantCulture);
                    }
                }

                hoge = subWindow.Attribute("width");
                if (hoge is not null)
                {
                    if (!string.IsNullOrEmpty(hoge.Value))
                    {
                        config.RentParkingEditorWindow.Width = Int32.Parse(hoge.Value, CultureInfo.InvariantCulture);
                    }
                }

                // Restore window sizes
                hoge = subWindow.Attribute("restoreTop");
                if (hoge is not null)
                {
                    if (Int32.TryParse(hoge.Value, out wY))
                    {
                        config.RentParkingEditorWindow.RestoreTop = wY;
                    }
                }

                hoge = subWindow.Attribute("restoreLeft");
                if (hoge is not null)
                {
                    if (Int32.TryParse(hoge.Value, out wX))
                    {
                        config.RentParkingEditorWindow.RestoreLeft = wX;
                    }
                }

                hoge = subWindow.Attribute("restoreHeight");
                if (hoge is not null)
                {
                    if (!string.IsNullOrEmpty(hoge.Value))
                    {
                        config.RentParkingEditorWindow.RestoreHeight = Int32.Parse(hoge.Value, CultureInfo.InvariantCulture);
                    }
                }

                hoge = subWindow.Attribute("restoreWidth");
                if (hoge is not null)
                {
                    if (!string.IsNullOrEmpty(hoge.Value))
                    {
                        config.RentParkingEditorWindow.RestoreWidth = Int32.Parse(hoge.Value, CultureInfo.InvariantCulture);
                    }
                }

                // Window state
                hoge = subWindow.Attribute("state");
                if (hoge is not null)
                {
                    if (hoge.Value == "Maximized")
                    {
                        // TODO: Since there is no restorebounds in AvaloniaUI or WinUI3.....
                        config.RentParkingEditorWindow.WindowState = WindowStateOption.Maximized;
                    }
                    else if (hoge.Value == "Normal")
                    {
                        config.RentParkingEditorWindow.WindowState = WindowStateOption.Restored;
                    }
                    else if (hoge.Value == "Minimized")
                    {
                        // Ignore minimized state, and restore to normal state.
                        config.RentParkingEditorWindow.WindowState = WindowStateOption.Restored;
                    }
                }

                #region == Layout ==


                #endregion

            }

            #endregion

            #region == RentParkingListingEditorWindow setting ==

            // Sub Window element
            subWindow = _xdoc.Root.Element("RentParkingListingEditorWindow");
            if (subWindow is not null)
            {
                int wY = 24;
                int wX = 24;

                // Window sizes
                var hoge = subWindow.Attribute("top");
                if (hoge is not null)
                {
                    if (Int32.TryParse(hoge.Value, out wY))
                    {
                        config.RentParkingListingEditorWindow.Top = wY;
                    }
                }

                hoge = subWindow.Attribute("left");
                if (hoge is not null)
                {
                    if (Int32.TryParse(hoge.Value, out wX))
                    {
                        config.RentParkingListingEditorWindow.Left = wX;
                    }
                }

                hoge = subWindow.Attribute("height");
                if (hoge is not null)
                {
                    if (!string.IsNullOrEmpty(hoge.Value))
                    {
                        config.RentParkingListingEditorWindow.Height = Int32.Parse(hoge.Value, CultureInfo.InvariantCulture);
                    }
                }

                hoge = subWindow.Attribute("width");
                if (hoge is not null)
                {
                    if (!string.IsNullOrEmpty(hoge.Value))
                    {
                        config.RentParkingListingEditorWindow.Width = Int32.Parse(hoge.Value, CultureInfo.InvariantCulture);
                    }
                }

                // Restore window sizes
                hoge = subWindow.Attribute("restoreTop");
                if (hoge is not null)
                {
                    if (Int32.TryParse(hoge.Value, out wY))
                    {
                        config.RentParkingListingEditorWindow.RestoreTop = wY;
                    }
                }

                hoge = subWindow.Attribute("restoreLeft");
                if (hoge is not null)
                {
                    if (Int32.TryParse(hoge.Value, out wX))
                    {
                        config.RentParkingListingEditorWindow.RestoreLeft = wX;
                    }
                }

                hoge = subWindow.Attribute("restoreHeight");
                if (hoge is not null)
                {
                    if (!string.IsNullOrEmpty(hoge.Value))
                    {
                        config.RentParkingListingEditorWindow.RestoreHeight = Int32.Parse(hoge.Value, CultureInfo.InvariantCulture);
                    }
                }

                hoge = subWindow.Attribute("restoreWidth");
                if (hoge is not null)
                {
                    if (!string.IsNullOrEmpty(hoge.Value))
                    {
                        config.RentParkingListingEditorWindow.RestoreWidth = Int32.Parse(hoge.Value, CultureInfo.InvariantCulture);
                    }
                }

                // Window state
                hoge = subWindow.Attribute("state");
                if (hoge is not null)
                {
                    if (hoge.Value == "Maximized")
                    {
                        // TODO: Since there is no restorebounds in AvaloniaUI or WinUI3.....
                        config.RentParkingListingEditorWindow.WindowState = WindowStateOption.Maximized;
                    }
                    else if (hoge.Value == "Normal")
                    {
                        config.RentParkingListingEditorWindow.WindowState = WindowStateOption.Restored;
                    }
                    else if (hoge.Value == "Minimized")
                    {
                        // Ignore minimized state, and restore to normal state.
                        config.RentParkingListingEditorWindow.WindowState = WindowStateOption.Restored;
                    }
                }

                #region == Layout ==


                #endregion

            }

            #endregion

            #region == LessorEditorWindow setting ==

            // Sub Window element
            subWindow = _xdoc.Root.Element("LessorEditorWindow");
            if (subWindow is not null)
            {
                int wY = 24;
                int wX = 24;

                // Window sizes
                var hoge = subWindow.Attribute("top");
                if (hoge is not null)
                {
                    if (Int32.TryParse(hoge.Value, out wY))
                    {
                        config.LessorEditorWindow.Top = wY;
                    }
                }

                hoge = subWindow.Attribute("left");
                if (hoge is not null)
                {
                    if (Int32.TryParse(hoge.Value, out wX))
                    {
                        config.LessorEditorWindow.Left = wX;
                    }
                }

                hoge = subWindow.Attribute("height");
                if (hoge is not null)
                {
                    if (!string.IsNullOrEmpty(hoge.Value))
                    {
                        config.LessorEditorWindow.Height = Int32.Parse(hoge.Value, CultureInfo.InvariantCulture);
                    }
                }

                hoge = subWindow.Attribute("width");
                if (hoge is not null)
                {
                    if (!string.IsNullOrEmpty(hoge.Value))
                    {
                        config.LessorEditorWindow.Width = Int32.Parse(hoge.Value, CultureInfo.InvariantCulture);
                    }
                }

                // Restore window sizes
                hoge = subWindow.Attribute("restoreTop");
                if (hoge is not null)
                {
                    if (Int32.TryParse(hoge.Value, out wY))
                    {
                        config.LessorEditorWindow.RestoreTop = wY;
                    }
                }

                hoge = subWindow.Attribute("restoreLeft");
                if (hoge is not null)
                {
                    if (Int32.TryParse(hoge.Value, out wX))
                    {
                        config.LessorEditorWindow.RestoreLeft = wX;
                    }
                }

                hoge = subWindow.Attribute("restoreHeight");
                if (hoge is not null)
                {
                    if (!string.IsNullOrEmpty(hoge.Value))
                    {
                        config.LessorEditorWindow.RestoreHeight = Int32.Parse(hoge.Value, CultureInfo.InvariantCulture);
                    }
                }

                hoge = subWindow.Attribute("restoreWidth");
                if (hoge is not null)
                {
                    if (!string.IsNullOrEmpty(hoge.Value))
                    {
                        config.LessorEditorWindow.RestoreWidth = Int32.Parse(hoge.Value, CultureInfo.InvariantCulture);
                    }
                }

                // Window state
                hoge = subWindow.Attribute("state");
                if (hoge is not null)
                {
                    if (hoge.Value == "Maximized")
                    {
                        // TODO: Since there is no restorebounds in AvaloniaUI or WinUI3.....
                        config.LessorEditorWindow.WindowState = WindowStateOption.Maximized;
                    }
                    else if (hoge.Value == "Normal")
                    {
                        config.LessorEditorWindow.WindowState = WindowStateOption.Restored;
                    }
                    else if (hoge.Value == "Minimized")
                    {
                        // Ignore minimized state, and restore to normal state.
                        config.LessorEditorWindow.WindowState = WindowStateOption.Restored;
                    }
                }

                #region == Layout ==


                #endregion

            }

            #endregion

            #region == LessorEditorWindow setting ==

            // Sub Window element
            subWindow = _xdoc.Root.Element("BrokerEditorWindow");
            if (subWindow is not null)
            {
                int wY = 24;
                int wX = 24;

                // Window sizes
                var hoge = subWindow.Attribute("top");
                if (hoge is not null)
                {
                    if (Int32.TryParse(hoge.Value, out wY))
                    {
                        config.BrokerEditorWindow.Top = wY;
                    }
                }

                hoge = subWindow.Attribute("left");
                if (hoge is not null)
                {
                    if (Int32.TryParse(hoge.Value, out wX))
                    {
                        config.BrokerEditorWindow.Left = wX;
                    }
                }

                hoge = subWindow.Attribute("height");
                if (hoge is not null)
                {
                    if (!string.IsNullOrEmpty(hoge.Value))
                    {
                        config.BrokerEditorWindow.Height = Int32.Parse(hoge.Value, CultureInfo.InvariantCulture);
                    }
                }

                hoge = subWindow.Attribute("width");
                if (hoge is not null)
                {
                    if (!string.IsNullOrEmpty(hoge.Value))
                    {
                        config.BrokerEditorWindow.Width = Int32.Parse(hoge.Value, CultureInfo.InvariantCulture);
                    }
                }

                // Restore window sizes
                hoge = subWindow.Attribute("restoreTop");
                if (hoge is not null)
                {
                    if (Int32.TryParse(hoge.Value, out wY))
                    {
                        config.BrokerEditorWindow.RestoreTop = wY;
                    }
                }

                hoge = subWindow.Attribute("restoreLeft");
                if (hoge is not null)
                {
                    if (Int32.TryParse(hoge.Value, out wX))
                    {
                        config.BrokerEditorWindow.RestoreLeft = wX;
                    }
                }

                hoge = subWindow.Attribute("restoreHeight");
                if (hoge is not null)
                {
                    if (!string.IsNullOrEmpty(hoge.Value))
                    {
                        config.BrokerEditorWindow.RestoreHeight = Int32.Parse(hoge.Value, CultureInfo.InvariantCulture);
                    }
                }

                hoge = subWindow.Attribute("restoreWidth");
                if (hoge is not null)
                {
                    if (!string.IsNullOrEmpty(hoge.Value))
                    {
                        config.BrokerEditorWindow.RestoreWidth = Int32.Parse(hoge.Value, CultureInfo.InvariantCulture);
                    }
                }

                // Window state
                hoge = subWindow.Attribute("state");
                if (hoge is not null)
                {
                    if (hoge.Value == "Maximized")
                    {
                        // TODO: Since there is no restorebounds in AvaloniaUI or WinUI3.....
                        config.BrokerEditorWindow.WindowState = WindowStateOption.Maximized;
                    }
                    else if (hoge.Value == "Normal")
                    {
                        config.BrokerEditorWindow.WindowState = WindowStateOption.Restored;
                    }
                    else if (hoge.Value == "Minimized")
                    {
                        // Ignore minimized state, and restore to normal state.
                        config.BrokerEditorWindow.WindowState = WindowStateOption.Restored;
                    }
                }

                #region == Layout ==


                #endregion

            }

            #endregion

            #region == Theme ==

            var opts = _xdoc.Root.Element("Theme");
            if (opts != null)
            {
                // Old name. Leave it for backward compatibility.
                var xvalue = opts.Attribute("current");
                if (xvalue != null)
                {
                    if (!string.IsNullOrEmpty(xvalue.Value))
                    {
                        if (Enum.TryParse(xvalue.Value, out ThemeOption cacheTheme))
                        {
                            config.Theme = cacheTheme;
                            //isFoundNewThemeSetting = true;
                        }
                    }
                }
                // Old name. Leave it for backward compatibility.
                xvalue = opts.Attribute("backdrop");
                if (xvalue != null)
                {
                    if (!string.IsNullOrEmpty(xvalue.Value))
                    {
                        if (Enum.TryParse(xvalue.Value, out SystemBackdropOption cacheBackdrop))
                        {
                            config.SystemBackdrop = cacheBackdrop;
                            //isFoundNewThemeSetting = true;
                        }
                    }
                }
                // New name. 
                xvalue = opts.Attribute("ThemeName");
                if (xvalue != null)
                {
                    if (!string.IsNullOrEmpty(xvalue.Value))
                    {
                        if (Enum.TryParse(xvalue.Value, out ThemeOption cacheTheme))
                        {
                            config.Theme = cacheTheme;
                            //isFoundNewThemeSetting = true;
                        }
                    }
                }
                // New name. 
                xvalue = opts.Attribute("SystemBackdrop");
                if (xvalue != null)
                {
                    if (!string.IsNullOrEmpty(xvalue.Value))
                    {
                        if (Enum.TryParse(xvalue.Value, out SystemBackdropOption cacheBackdrop))
                        {
                            config.SystemBackdrop = cacheBackdrop;
                            //isFoundNewThemeSetting = true;
                        }
                    }
                }
            }

            #endregion

            #region == Options ==
            /*
            // TODO: Change to "Options" in the future, but keep "Opts" for backward compatibility.
            opts = _xdoc.Root.Element("Opts");
            if (opts is not null)
            {
                var hoge = opts.Attribute("isAutoScrollToNowPlaying");
                if (hoge is not null)
                {
                    if (hoge.Value == "True")
                    {
                        config.IsAutoScrollToNowPlaying = true;
                    }
                    else
                    {
                        config.IsAutoScrollToNowPlaying = false;
                    }
                }

                hoge = opts.Attribute("isArtistSortWithoutThePrefix");
                if (hoge is not null)
                {
                    if (hoge.Value == "True")
                    {
                        config.IsArtistSortWithoutThePrefix = true;
                    }
                    else
                    {
                        config.IsArtistSortWithoutThePrefix = false;
                    }
                }

                hoge = opts.Attribute("isAlbumSortWithoutThePrefix");
                if (hoge is not null)
                {
                    if (hoge.Value == "True")
                    {
                        config.IsAlbumSortWithoutThePrefix = true;
                    }
                    else
                    {
                        config.IsAlbumSortWithoutThePrefix = false;
                    }
                }

                hoge = opts.Attribute("isUpdateOnStartup");
                if (hoge is not null)
                {
                    if (hoge.Value == "True")
                    {
                        config.IsUpdateOnStartup = true;
                    }
                    else
                    {
                        config.IsUpdateOnStartup = false;
                    }
                }

                hoge = opts.Attribute("isDownloadAlbumArtEmbeddedUsingReadPicture");
                if (hoge is not null)
                {
                    if (hoge.Value == "True")
                    {
                        config.IsDownloadAlbumArtEmbeddedUsingReadPicture = true;

                    }
                    else
                    {
                        config.IsDownloadAlbumArtEmbeddedUsingReadPicture = false;
                    }
                }

                hoge = opts.Attribute("isForceSetVolumeExplicitly");
                if (hoge is not null)
                {
                    if (hoge.Value == "True")
                    {
                        config.IsForceSetVolumeExplicitly = true;

                    }
                    else
                    {
                        config.IsForceSetVolumeExplicitly = false;
                    }
                }
            }
            */
            #endregion

            _isConfigLoaded = true;
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Error loading configuration: {ex}");
            _appendErrorLog("Error loading configuration", ex.ToString());
        }

        CurrentAppSettings = config;

        return CurrentAppSettings;
    }

    public async Task SaveConfigurationAsync()
    {
        if (!_isInitialized)
        {
            throw new InvalidOperationException("ConfigurationService is not initialized.");
        }

        // Make sure Window and settings have been fully loaded and not overriding with empty data.
        if (!_isConfigLoaded)
        {
            // Should be fine now. -> Don't return, because we want to save the configuration even if it hasn't been loaded yet, like the first time.
            //return;
        }
        if (string.IsNullOrEmpty(_configFilePath))
        {
            throw new InvalidOperationException("Configuration file path is not set.");
        }

        Debug.WriteLine($"ConfigurationService SaveConfigurationAsync(): {_configFilePath}");

        // TODO: Load xdoc from global variable if exists, and apply changes to it, then save it back to file.
        //_xdoc

        var config = CurrentAppSettings;

        XmlDocument doc = new();
        XmlDeclaration xmlDeclaration = doc.CreateXmlDeclaration("1.0", "UTF-8", null);
        doc.InsertBefore(xmlDeclaration, doc.DocumentElement);

        // Root Document Element
        XmlElement root = doc.CreateElement(string.Empty, "App", string.Empty);
        doc.AppendChild(root);

        XmlAttribute attrs;

        #region == Main Window settings ==

        var w = config.MainWindow;
        //double windowWidth = 780;

        // Main Window element
        XmlElement mainWindow = doc.CreateElement(string.Empty, "MainWindow", string.Empty);

        // Main Window attributes

        // Window sizes
        attrs = doc.CreateAttribute("height");
        attrs.Value = w.WindowState == WindowStateOption.Restored ? w.Height.ToString(CultureInfo.InvariantCulture) : w.RestoreHeight.ToString(CultureInfo.InvariantCulture);
        mainWindow.SetAttributeNode(attrs);

        attrs = doc.CreateAttribute("width");
        attrs.Value = w.WindowState == WindowStateOption.Restored ? w.Width.ToString(CultureInfo.InvariantCulture) : w.RestoreWidth.ToString(CultureInfo.InvariantCulture);

        mainWindow.SetAttributeNode(attrs);

        attrs = doc.CreateAttribute("top");
        attrs.Value = w.WindowState == WindowStateOption.Restored ? w.Top.ToString(CultureInfo.InvariantCulture) : w.RestoreTop.ToString(CultureInfo.InvariantCulture);
        mainWindow.SetAttributeNode(attrs);

        attrs = doc.CreateAttribute("left");
        attrs.Value = w.WindowState == WindowStateOption.Restored ? w.Left.ToString(CultureInfo.InvariantCulture) : w.RestoreLeft.ToString(CultureInfo.InvariantCulture);
        mainWindow.SetAttributeNode(attrs);

        // Restore window sizes
        attrs = doc.CreateAttribute("restoreHeight");
        attrs.Value = w.RestoreHeight.ToString(CultureInfo.InvariantCulture);
        mainWindow.SetAttributeNode(attrs);

        attrs = doc.CreateAttribute("restoreWidth");
        attrs.Value = w.RestoreWidth.ToString(CultureInfo.InvariantCulture);
        mainWindow.SetAttributeNode(attrs);

        attrs = doc.CreateAttribute("restoreTop");
        attrs.Value = w.RestoreTop.ToString(CultureInfo.InvariantCulture);
        mainWindow.SetAttributeNode(attrs);

        attrs = doc.CreateAttribute("restoreLeft");
        attrs.Value = w.RestoreLeft.ToString(CultureInfo.InvariantCulture);
        mainWindow.SetAttributeNode(attrs);

        attrs = doc.CreateAttribute("state");
        attrs.Value = w.WindowState switch
        {
            WindowStateOption.Maximized => "Maximized",
            WindowStateOption.Restored => "Normal",
            WindowStateOption.Minimized => "Minimized",
            _ => attrs.Value
        };
        mainWindow.SetAttributeNode(attrs);

        #region == Layout ==


        #endregion

        // set MainWindow element to root.
        root.AppendChild(mainWindow);

        #endregion

        #region == RentResidentialEditorWindow settings ==

        w = config.RentResidentialEditorWindow;
        // Window element
        XmlElement subWindow = doc.CreateElement(string.Empty, "RentResidentialEditorWindow", string.Empty);

        // Window attributes

        attrs = doc.CreateAttribute("height");
        attrs.Value = w.WindowState == WindowStateOption.Restored ? w.Height.ToString(CultureInfo.InvariantCulture) : w.RestoreHeight.ToString(CultureInfo.InvariantCulture);
        subWindow.SetAttributeNode(attrs);

        attrs = doc.CreateAttribute("width");
        attrs.Value = w.WindowState == WindowStateOption.Restored ? w.Width.ToString(CultureInfo.InvariantCulture) : w.RestoreWidth.ToString(CultureInfo.InvariantCulture);

        subWindow.SetAttributeNode(attrs);

        attrs = doc.CreateAttribute("top");
        attrs.Value = w.WindowState == WindowStateOption.Restored ? w.Top.ToString(CultureInfo.InvariantCulture) : w.RestoreTop.ToString(CultureInfo.InvariantCulture);
        subWindow.SetAttributeNode(attrs);

        attrs = doc.CreateAttribute("left");
        attrs.Value = w.WindowState == WindowStateOption.Restored ? w.Left.ToString(CultureInfo.InvariantCulture) : w.RestoreLeft.ToString(CultureInfo.InvariantCulture);
        subWindow.SetAttributeNode(attrs);

        // Restore window sizes
        attrs = doc.CreateAttribute("restoreHeight");
        attrs.Value = w.RestoreHeight.ToString(CultureInfo.InvariantCulture);
        subWindow.SetAttributeNode(attrs);

        attrs = doc.CreateAttribute("restoreWidth");
        attrs.Value = w.RestoreWidth.ToString(CultureInfo.InvariantCulture);
        subWindow.SetAttributeNode(attrs);

        attrs = doc.CreateAttribute("restoreTop");
        attrs.Value = w.RestoreTop.ToString(CultureInfo.InvariantCulture);
        subWindow.SetAttributeNode(attrs);

        attrs = doc.CreateAttribute("restoreLeft");
        attrs.Value = w.RestoreLeft.ToString(CultureInfo.InvariantCulture);
        subWindow.SetAttributeNode(attrs);

        attrs = doc.CreateAttribute("state");
        attrs.Value = w.WindowState switch
        {
            WindowStateOption.Maximized => "Maximized",
            WindowStateOption.Restored => "Normal",
            WindowStateOption.Minimized => "Minimized",
            _ => attrs.Value
        };
        subWindow.SetAttributeNode(attrs);

        #region == Layout ==


        #endregion

        // set subWindow element to root.
        root.AppendChild(subWindow);

        #endregion

        #region == RentResidentialListingEditorWindow settings ==

        w = config.RentResidentialListingEditorWindow;
        // Window element
        subWindow = doc.CreateElement(string.Empty, "RentResidentialListingEditorWindow", string.Empty);

        // Window attributes

        attrs = doc.CreateAttribute("height");
        attrs.Value = w.WindowState == WindowStateOption.Restored ? w.Height.ToString(CultureInfo.InvariantCulture) : w.RestoreHeight.ToString(CultureInfo.InvariantCulture);
        subWindow.SetAttributeNode(attrs);

        attrs = doc.CreateAttribute("width");
        attrs.Value = w.WindowState == WindowStateOption.Restored ? w.Width.ToString(CultureInfo.InvariantCulture) : w.RestoreWidth.ToString(CultureInfo.InvariantCulture);

        subWindow.SetAttributeNode(attrs);

        attrs = doc.CreateAttribute("top");
        attrs.Value = w.WindowState == WindowStateOption.Restored ? w.Top.ToString(CultureInfo.InvariantCulture) : w.RestoreTop.ToString(CultureInfo.InvariantCulture);
        subWindow.SetAttributeNode(attrs);

        attrs = doc.CreateAttribute("left");
        attrs.Value = w.WindowState == WindowStateOption.Restored ? w.Left.ToString(CultureInfo.InvariantCulture) : w.RestoreLeft.ToString(CultureInfo.InvariantCulture);
        subWindow.SetAttributeNode(attrs);

        // Restore window sizes
        attrs = doc.CreateAttribute("restoreHeight");
        attrs.Value = w.RestoreHeight.ToString(CultureInfo.InvariantCulture);
        subWindow.SetAttributeNode(attrs);

        attrs = doc.CreateAttribute("restoreWidth");
        attrs.Value = w.RestoreWidth.ToString(CultureInfo.InvariantCulture);
        subWindow.SetAttributeNode(attrs);

        attrs = doc.CreateAttribute("restoreTop");
        attrs.Value = w.RestoreTop.ToString(CultureInfo.InvariantCulture);
        subWindow.SetAttributeNode(attrs);

        attrs = doc.CreateAttribute("restoreLeft");
        attrs.Value = w.RestoreLeft.ToString(CultureInfo.InvariantCulture);
        subWindow.SetAttributeNode(attrs);

        attrs = doc.CreateAttribute("state");
        attrs.Value = w.WindowState switch
        {
            WindowStateOption.Maximized => "Maximized",
            WindowStateOption.Restored => "Normal",
            WindowStateOption.Minimized => "Minimized",
            _ => attrs.Value
        };
        subWindow.SetAttributeNode(attrs);

        #region == Layout ==


        #endregion

        // set subWindow element to root.
        root.AppendChild(subWindow);

        #endregion

        #region == RentCommercialEditorWindow settings ==

        w = config.RentCommercialEditorWindow;
        // Window element
        subWindow = doc.CreateElement(string.Empty, "RentCommercialEditorWindow", string.Empty);

        // Window attributes

        attrs = doc.CreateAttribute("height");
        attrs.Value = w.WindowState == WindowStateOption.Restored ? w.Height.ToString(CultureInfo.InvariantCulture) : w.RestoreHeight.ToString(CultureInfo.InvariantCulture);
        subWindow.SetAttributeNode(attrs);

        attrs = doc.CreateAttribute("width");
        attrs.Value = w.WindowState == WindowStateOption.Restored ? w.Width.ToString(CultureInfo.InvariantCulture) : w.RestoreWidth.ToString(CultureInfo.InvariantCulture);

        subWindow.SetAttributeNode(attrs);

        attrs = doc.CreateAttribute("top");
        attrs.Value = w.WindowState == WindowStateOption.Restored ? w.Top.ToString(CultureInfo.InvariantCulture) : w.RestoreTop.ToString(CultureInfo.InvariantCulture);
        subWindow.SetAttributeNode(attrs);

        attrs = doc.CreateAttribute("left");
        attrs.Value = w.WindowState == WindowStateOption.Restored ? w.Left.ToString(CultureInfo.InvariantCulture) : w.RestoreLeft.ToString(CultureInfo.InvariantCulture);
        subWindow.SetAttributeNode(attrs);

        // Restore window sizes
        attrs = doc.CreateAttribute("restoreHeight");
        attrs.Value = w.RestoreHeight.ToString(CultureInfo.InvariantCulture);
        subWindow.SetAttributeNode(attrs);

        attrs = doc.CreateAttribute("restoreWidth");
        attrs.Value = w.RestoreWidth.ToString(CultureInfo.InvariantCulture);
        subWindow.SetAttributeNode(attrs);

        attrs = doc.CreateAttribute("restoreTop");
        attrs.Value = w.RestoreTop.ToString(CultureInfo.InvariantCulture);
        subWindow.SetAttributeNode(attrs);

        attrs = doc.CreateAttribute("restoreLeft");
        attrs.Value = w.RestoreLeft.ToString(CultureInfo.InvariantCulture);
        subWindow.SetAttributeNode(attrs);

        attrs = doc.CreateAttribute("state");
        attrs.Value = w.WindowState switch
        {
            WindowStateOption.Maximized => "Maximized",
            WindowStateOption.Restored => "Normal",
            WindowStateOption.Minimized => "Minimized",
            _ => attrs.Value
        };
        subWindow.SetAttributeNode(attrs);

        #region == Layout ==


        #endregion

        // set subWindow element to root.
        root.AppendChild(subWindow);

        #endregion

        #region == RentCommercialListingEditorWindow settings ==

        w = config.RentCommercialListingEditorWindow;
        // Window element
        subWindow = doc.CreateElement(string.Empty, "RentCommercialListingEditorWindow", string.Empty);

        // Window attributes

        attrs = doc.CreateAttribute("height");
        attrs.Value = w.WindowState == WindowStateOption.Restored ? w.Height.ToString(CultureInfo.InvariantCulture) : w.RestoreHeight.ToString(CultureInfo.InvariantCulture);
        subWindow.SetAttributeNode(attrs);

        attrs = doc.CreateAttribute("width");
        attrs.Value = w.WindowState == WindowStateOption.Restored ? w.Width.ToString(CultureInfo.InvariantCulture) : w.RestoreWidth.ToString(CultureInfo.InvariantCulture);

        subWindow.SetAttributeNode(attrs);

        attrs = doc.CreateAttribute("top");
        attrs.Value = w.WindowState == WindowStateOption.Restored ? w.Top.ToString(CultureInfo.InvariantCulture) : w.RestoreTop.ToString(CultureInfo.InvariantCulture);
        subWindow.SetAttributeNode(attrs);

        attrs = doc.CreateAttribute("left");
        attrs.Value = w.WindowState == WindowStateOption.Restored ? w.Left.ToString(CultureInfo.InvariantCulture) : w.RestoreLeft.ToString(CultureInfo.InvariantCulture);
        subWindow.SetAttributeNode(attrs);

        // Restore window sizes
        attrs = doc.CreateAttribute("restoreHeight");
        attrs.Value = w.RestoreHeight.ToString(CultureInfo.InvariantCulture);
        subWindow.SetAttributeNode(attrs);

        attrs = doc.CreateAttribute("restoreWidth");
        attrs.Value = w.RestoreWidth.ToString(CultureInfo.InvariantCulture);
        subWindow.SetAttributeNode(attrs);

        attrs = doc.CreateAttribute("restoreTop");
        attrs.Value = w.RestoreTop.ToString(CultureInfo.InvariantCulture);
        subWindow.SetAttributeNode(attrs);

        attrs = doc.CreateAttribute("restoreLeft");
        attrs.Value = w.RestoreLeft.ToString(CultureInfo.InvariantCulture);
        subWindow.SetAttributeNode(attrs);

        attrs = doc.CreateAttribute("state");
        attrs.Value = w.WindowState switch
        {
            WindowStateOption.Maximized => "Maximized",
            WindowStateOption.Restored => "Normal",
            WindowStateOption.Minimized => "Minimized",
            _ => attrs.Value
        };
        subWindow.SetAttributeNode(attrs);

        #region == Layout ==


        #endregion

        // set subWindow element to root.
        root.AppendChild(subWindow);

        #endregion

        #region == RentParkingEditorWindow settings ==

        w = config.RentParkingEditorWindow;
        // Window element
        subWindow = doc.CreateElement(string.Empty, "RentParkingEditorWindow", string.Empty);

        // Window attributes

        attrs = doc.CreateAttribute("height");
        attrs.Value = w.WindowState == WindowStateOption.Restored ? w.Height.ToString(CultureInfo.InvariantCulture) : w.RestoreHeight.ToString(CultureInfo.InvariantCulture);
        subWindow.SetAttributeNode(attrs);

        attrs = doc.CreateAttribute("width");
        attrs.Value = w.WindowState == WindowStateOption.Restored ? w.Width.ToString(CultureInfo.InvariantCulture) : w.RestoreWidth.ToString(CultureInfo.InvariantCulture);

        subWindow.SetAttributeNode(attrs);

        attrs = doc.CreateAttribute("top");
        attrs.Value = w.WindowState == WindowStateOption.Restored ? w.Top.ToString(CultureInfo.InvariantCulture) : w.RestoreTop.ToString(CultureInfo.InvariantCulture);
        subWindow.SetAttributeNode(attrs);

        attrs = doc.CreateAttribute("left");
        attrs.Value = w.WindowState == WindowStateOption.Restored ? w.Left.ToString(CultureInfo.InvariantCulture) : w.RestoreLeft.ToString(CultureInfo.InvariantCulture);
        subWindow.SetAttributeNode(attrs);

        // Restore window sizes
        attrs = doc.CreateAttribute("restoreHeight");
        attrs.Value = w.RestoreHeight.ToString(CultureInfo.InvariantCulture);
        subWindow.SetAttributeNode(attrs);

        attrs = doc.CreateAttribute("restoreWidth");
        attrs.Value = w.RestoreWidth.ToString(CultureInfo.InvariantCulture);
        subWindow.SetAttributeNode(attrs);

        attrs = doc.CreateAttribute("restoreTop");
        attrs.Value = w.RestoreTop.ToString(CultureInfo.InvariantCulture);
        subWindow.SetAttributeNode(attrs);

        attrs = doc.CreateAttribute("restoreLeft");
        attrs.Value = w.RestoreLeft.ToString(CultureInfo.InvariantCulture);
        subWindow.SetAttributeNode(attrs);

        attrs = doc.CreateAttribute("state");
        attrs.Value = w.WindowState switch
        {
            WindowStateOption.Maximized => "Maximized",
            WindowStateOption.Restored => "Normal",
            WindowStateOption.Minimized => "Minimized",
            _ => attrs.Value
        };
        subWindow.SetAttributeNode(attrs);

        #region == Layout ==


        #endregion

        // set subWindow element to root.
        root.AppendChild(subWindow);

        #endregion

        #region == RentParkingListingEditorWindow settings ==

        w = config.RentParkingListingEditorWindow;
        // Window element
        subWindow = doc.CreateElement(string.Empty, "RentParkingListingEditorWindow", string.Empty);

        // Window attributes

        attrs = doc.CreateAttribute("height");
        attrs.Value = w.WindowState == WindowStateOption.Restored ? w.Height.ToString(CultureInfo.InvariantCulture) : w.RestoreHeight.ToString(CultureInfo.InvariantCulture);
        subWindow.SetAttributeNode(attrs);

        attrs = doc.CreateAttribute("width");
        attrs.Value = w.WindowState == WindowStateOption.Restored ? w.Width.ToString(CultureInfo.InvariantCulture) : w.RestoreWidth.ToString(CultureInfo.InvariantCulture);

        subWindow.SetAttributeNode(attrs);

        attrs = doc.CreateAttribute("top");
        attrs.Value = w.WindowState == WindowStateOption.Restored ? w.Top.ToString(CultureInfo.InvariantCulture) : w.RestoreTop.ToString(CultureInfo.InvariantCulture);
        subWindow.SetAttributeNode(attrs);

        attrs = doc.CreateAttribute("left");
        attrs.Value = w.WindowState == WindowStateOption.Restored ? w.Left.ToString(CultureInfo.InvariantCulture) : w.RestoreLeft.ToString(CultureInfo.InvariantCulture);
        subWindow.SetAttributeNode(attrs);

        // Restore window sizes
        attrs = doc.CreateAttribute("restoreHeight");
        attrs.Value = w.RestoreHeight.ToString(CultureInfo.InvariantCulture);
        subWindow.SetAttributeNode(attrs);

        attrs = doc.CreateAttribute("restoreWidth");
        attrs.Value = w.RestoreWidth.ToString(CultureInfo.InvariantCulture);
        subWindow.SetAttributeNode(attrs);

        attrs = doc.CreateAttribute("restoreTop");
        attrs.Value = w.RestoreTop.ToString(CultureInfo.InvariantCulture);
        subWindow.SetAttributeNode(attrs);

        attrs = doc.CreateAttribute("restoreLeft");
        attrs.Value = w.RestoreLeft.ToString(CultureInfo.InvariantCulture);
        subWindow.SetAttributeNode(attrs);

        attrs = doc.CreateAttribute("state");
        attrs.Value = w.WindowState switch
        {
            WindowStateOption.Maximized => "Maximized",
            WindowStateOption.Restored => "Normal",
            WindowStateOption.Minimized => "Minimized",
            _ => attrs.Value
        };
        subWindow.SetAttributeNode(attrs);

        #region == Layout ==


        #endregion

        // set subWindow element to root.
        root.AppendChild(subWindow);

        #endregion

        #region == LessorEditorWindow settings ==

        w = config.LessorEditorWindow;
        // Window element
        subWindow = doc.CreateElement(string.Empty, "LessorEditorWindow", string.Empty);

        // Window attributes

        attrs = doc.CreateAttribute("height");
        attrs.Value = w.WindowState == WindowStateOption.Restored ? w.Height.ToString(CultureInfo.InvariantCulture) : w.RestoreHeight.ToString(CultureInfo.InvariantCulture);
        subWindow.SetAttributeNode(attrs);

        attrs = doc.CreateAttribute("width");
        attrs.Value = w.WindowState == WindowStateOption.Restored ? w.Width.ToString(CultureInfo.InvariantCulture) : w.RestoreWidth.ToString(CultureInfo.InvariantCulture);

        subWindow.SetAttributeNode(attrs);

        attrs = doc.CreateAttribute("top");
        attrs.Value = w.WindowState == WindowStateOption.Restored ? w.Top.ToString(CultureInfo.InvariantCulture) : w.RestoreTop.ToString(CultureInfo.InvariantCulture);
        subWindow.SetAttributeNode(attrs);

        attrs = doc.CreateAttribute("left");
        attrs.Value = w.WindowState == WindowStateOption.Restored ? w.Left.ToString(CultureInfo.InvariantCulture) : w.RestoreLeft.ToString(CultureInfo.InvariantCulture);
        subWindow.SetAttributeNode(attrs);

        // Restore window sizes
        attrs = doc.CreateAttribute("restoreHeight");
        attrs.Value = w.RestoreHeight.ToString(CultureInfo.InvariantCulture);
        subWindow.SetAttributeNode(attrs);

        attrs = doc.CreateAttribute("restoreWidth");
        attrs.Value = w.RestoreWidth.ToString(CultureInfo.InvariantCulture);
        subWindow.SetAttributeNode(attrs);

        attrs = doc.CreateAttribute("restoreTop");
        attrs.Value = w.RestoreTop.ToString(CultureInfo.InvariantCulture);
        subWindow.SetAttributeNode(attrs);

        attrs = doc.CreateAttribute("restoreLeft");
        attrs.Value = w.RestoreLeft.ToString(CultureInfo.InvariantCulture);
        subWindow.SetAttributeNode(attrs);

        attrs = doc.CreateAttribute("state");
        attrs.Value = w.WindowState switch
        {
            WindowStateOption.Maximized => "Maximized",
            WindowStateOption.Restored => "Normal",
            WindowStateOption.Minimized => "Minimized",
            _ => attrs.Value
        };
        subWindow.SetAttributeNode(attrs);

        #region == Layout ==


        #endregion

        // set subWindow element to root.
        root.AppendChild(subWindow);

        #endregion

        #region == BrokerEditorWindow settings ==

        w = config.BrokerEditorWindow;
        // Window element
        subWindow = doc.CreateElement(string.Empty, "BrokerEditorWindow", string.Empty);

        // Window attributes

        attrs = doc.CreateAttribute("height");
        attrs.Value = w.WindowState == WindowStateOption.Restored ? w.Height.ToString(CultureInfo.InvariantCulture) : w.RestoreHeight.ToString(CultureInfo.InvariantCulture);
        subWindow.SetAttributeNode(attrs);

        attrs = doc.CreateAttribute("width");
        attrs.Value = w.WindowState == WindowStateOption.Restored ? w.Width.ToString(CultureInfo.InvariantCulture) : w.RestoreWidth.ToString(CultureInfo.InvariantCulture);

        subWindow.SetAttributeNode(attrs);

        attrs = doc.CreateAttribute("top");
        attrs.Value = w.WindowState == WindowStateOption.Restored ? w.Top.ToString(CultureInfo.InvariantCulture) : w.RestoreTop.ToString(CultureInfo.InvariantCulture);
        subWindow.SetAttributeNode(attrs);

        attrs = doc.CreateAttribute("left");
        attrs.Value = w.WindowState == WindowStateOption.Restored ? w.Left.ToString(CultureInfo.InvariantCulture) : w.RestoreLeft.ToString(CultureInfo.InvariantCulture);
        subWindow.SetAttributeNode(attrs);

        // Restore window sizes
        attrs = doc.CreateAttribute("restoreHeight");
        attrs.Value = w.RestoreHeight.ToString(CultureInfo.InvariantCulture);
        subWindow.SetAttributeNode(attrs);

        attrs = doc.CreateAttribute("restoreWidth");
        attrs.Value = w.RestoreWidth.ToString(CultureInfo.InvariantCulture);
        subWindow.SetAttributeNode(attrs);

        attrs = doc.CreateAttribute("restoreTop");
        attrs.Value = w.RestoreTop.ToString(CultureInfo.InvariantCulture);
        subWindow.SetAttributeNode(attrs);

        attrs = doc.CreateAttribute("restoreLeft");
        attrs.Value = w.RestoreLeft.ToString(CultureInfo.InvariantCulture);
        subWindow.SetAttributeNode(attrs);

        attrs = doc.CreateAttribute("state");
        attrs.Value = w.WindowState switch
        {
            WindowStateOption.Maximized => "Maximized",
            WindowStateOption.Restored => "Normal",
            WindowStateOption.Minimized => "Minimized",
            _ => attrs.Value
        };
        subWindow.SetAttributeNode(attrs);

        #region == Layout ==


        #endregion

        // set subWindow element to root.
        root.AppendChild(subWindow);

        #endregion

        #region == Theme ==

        XmlElement thm = doc.CreateElement(string.Empty, "Theme", string.Empty);

        attrs = doc.CreateAttribute("ThemeName");
        attrs.Value = config.Theme.ToString();
        thm.SetAttributeNode(attrs);

        attrs = doc.CreateAttribute("SystemBackdrop");
        attrs.Value = config.SystemBackdrop.ToString();
        thm.SetAttributeNode(attrs);

        /// 
        root.AppendChild(thm);

        #endregion

        #region == Options ==

        #endregion

        try
        {
            var temporaryPath = _configFilePath + ".tmp";
            doc.Save(temporaryPath);
            File.Move(temporaryPath, _configFilePath, overwrite: true);
        }
        //catch (System.IO.FileNotFoundException) { }
        catch (Exception ex)
        {
            _appendErrorLog("Exception@SaveConfigurationAsync", ex.ToString());
        }

    }

}
