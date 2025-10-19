using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Controls;
using System.Runtime.InteropServices;
using System.Security;
using System.Text.RegularExpressions;

namespace EnsureDatabaseConnected;

public enum AuthenticationType
{
    UserAndPassword,
    WindowsCredentials
}

public enum DatabaseType
{
    MySql,
    SqlServer,
    PostgreSql,
    Sqlite
}

public partial class MainWindow
{
    public static List<Database> Databases => Database.Databases;
    public static List<Authentication> Authentications => Authentication.Authentications;

    public MainWindow()
    {
        InitializeComponent();
        DataContext = this;
    }

    private void ButtonBase_OnClick(object sender, RoutedEventArgs e)
    {
        switch (((Button)sender).Name)
        {
            case "CloseBtn":
                Close();
                break;
            
            case "MinimizeBtn":
                WindowState = WindowState.Minimized;
                break;
        }
    }

    private void DragWindow_MouseDown(object sender, MouseButtonEventArgs e)
    {
        WindowInteropHelper helper = new(this);
        SendMessage(helper.Handle, 161, 2, 0);
    }
    
    [DllImport("user32.dll")]
    private static extern IntPtr SendMessage(IntPtr hWnd, int wMsg, int wParam, int lParam);

    // Logic
    private DatabaseType GetDataSource() =>
        (DatabaseType)DbDataSource.SelectedIndex;
    private string GetHost() =>
        DbHost.Text;
    private void SetHost(string? host) =>
        DbHost.Text = string.IsNullOrEmpty(host) ? string.Empty : host;
    private void EnableHost(bool val) =>
        DbHost.IsEnabled = val;
    
    private int GetPort() =>
        int.Parse(string.IsNullOrEmpty(DbPort.Text) ? "0" : DbPort.Text);
    private string GetPortPart(string prepender) =>
        string.IsNullOrEmpty(DbPort.Text) ? string.Empty : $"{prepender}{DbPort.Text}";
    private void SetPort(int? port) =>
        DbPort.Text = port is null ? string.Empty : port.ToString()!;
    private void EnablePort(bool val) =>
        DbPort.IsEnabled = val;
    
    private string GetFilename() =>
        DbFilename.Text;
    private void SetFilename(string? filename) =>
        DbFilename.Text = string.IsNullOrEmpty(filename) ? string.Empty : filename;
    private void EnableFilename(bool val) =>
        DbFilename.IsEnabled = val;
    
    private string GetDbName() =>
        DbName.Text;
    private void SetDbName(string? dbName) =>
        DbName.Text = string.IsNullOrEmpty(dbName) ? string.Empty : dbName;
    private void EnableDbName(bool val) =>
        DbName.IsEnabled = val;
    
    private AuthenticationType GetAuthentication() =>
        (AuthenticationType)DbAuthentication.SelectedIndex;

    private void SelectAuthentication(AuthenticationType? type)
    {
        if (type is null)
            DbAuthentication.SelectedItem = null;
        else
            DbAuthentication.SelectedIndex = (int)type;
    }
    private void EnableAuthentication(bool val) =>
        DbAuthentication.IsEnabled = val;
    
    private string GetUser() =>
        DbUser.Text;
    private void SetUser(string? user) =>
        DbUser.Text = user ?? string.Empty;
    private void EnableUser(bool val) =>
        DbUser.IsEnabled = val;
    
    private SecureString GetPassword() =>
        DbPassword.SecurePassword;
    private void SetPassword(string? password) =>
        DbPassword.Password = password ?? string.Empty;
    private string GetEncodedPassword() =>
        DbPassword.Password;
    private string GetStarsPassword() =>
        new('*', GetPassword().Length);
    private void EnablePassword(bool val) =>
        DbPassword.IsEnabled = val;
    
    private string GetUrl() =>
        DbUrl.Text;
    private void SetUrl(string? url) =>
        DbUrl.Text = string.IsNullOrEmpty(url) ? string.Empty : url;

    private void DbDataSource_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        switch (GetDataSource())
        {
            case DatabaseType.MySql:
                SetHost("localhost");
                SetPort(3306);
                SetDbName("sample");
                SetUser("root");
                SetFilename(string.Empty);
                SetUrl($"server={GetHost()}/{GetDbName()}{GetPortPart(":")};uid={GetUser()};pwd=;");
                SelectAuthentication(AuthenticationType.UserAndPassword);
                
                EnableHost(true);
                EnablePort(true);
                EnableDbName(true);
                EnableFilename(false);
                EnableAuthentication(false);
                break;
            
            case DatabaseType.SqlServer:
                SetHost("localhost");
                SetFilename(null);
                SetDbName("master");
                SetPort(1433);
                SetUrl($"Server={GetHost()};Database={GetDbName()}{GetPortPart(",")};Trusted_Connection=True");
                SelectAuthentication(AuthenticationType.WindowsCredentials);
                SetUser(null);
                SetPassword(null);
                
                EnableHost(true);
                EnablePort(true);
                EnableDbName(true);
                EnableFilename(false);
                EnableAuthentication(true);
                EnableUser(true);
                EnablePassword(true);
                break;
            
            case DatabaseType.PostgreSql:
                SetHost("localhost");
                SetFilename(null);
                SetDbName("postgres");
                SetPort(5432);
                SetUrl($"server={GetHost()}{GetPortPart(":")}");
                SelectAuthentication(AuthenticationType.UserAndPassword);
                SetUser("postgres");
                
                EnableHost(true);
                EnablePort(true);
                EnableDbName(true);
                EnableFilename(false);
                EnableAuthentication(true);
                EnableUser(true);
                EnablePassword(true);
                break;
            
            default:
            case DatabaseType.Sqlite:
                SetHost(null);
                SetFilename("db.sqlite");
                SetDbName(null);
                SetPort(null);
                SetUser(null);
                SetPassword(null);
                SetUrl($"Data Source={GetFilename()}");
                SelectAuthentication(null);
                
                EnableHost(false);
                EnablePort(false);
                EnableDbName(false);
                EnableFilename(true);
                EnableAuthentication(false);
                EnableUser(false);
                EnablePassword(false);
                break;
        }
    }

    private void DbHost_OnTextChanged(object sender, TextChangedEventArgs e) =>
        UpdateConnectionString();

    private void DbPort_OnTextChanged(object sender, TextChangedEventArgs e)
    {
        UpdateConnectionString();
        if (sender is not TextBox textBox) return;
        if (textBox.Text.All(char.IsDigit)) return;
        textBox.Text = new string(textBox.Text.Where(char.IsDigit).ToArray());
        textBox.SelectionStart = textBox.Text.Length;
    }

    private void DbInstance_OnTextChanged(object sender, TextChangedEventArgs e) =>
        UpdateConnectionString();

    private void DbName_OnTextChanged(object sender, TextChangedEventArgs e) =>
        UpdateConnectionString();

    private void DbAuthentication_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        switch (GetAuthentication())
        {
            case AuthenticationType.UserAndPassword:
                EnableUser(true);
                EnablePassword(true);
                break;

            default:
            case AuthenticationType.WindowsCredentials:
                EnableUser(false);
                EnablePassword(false);
                break;
        }
        
        UpdateConnectionString();
    }

    private void DbUser_OnTextChanged(object sender, TextChangedEventArgs e) =>
        UpdateConnectionString();

    private void DbPassword_OnPasswordChanged(object sender, RoutedEventArgs e) =>
        UpdateConnectionString();

    // Update connectionString
    private void UpdateConnectionString()
    {
        switch (GetDataSource())
        {
            case DatabaseType.MySql:
                UpdateMySqlConnectionString();
                break;
            
            case DatabaseType.SqlServer:
                UpdateSqlServerConnectionString();
                break;
            
            case DatabaseType.PostgreSql:
                UpdatePostgreSqlConnectionString();
                break;
            
            default:
            case DatabaseType.Sqlite:
                UpdateSqliteConnectionString();
                break;
        }
    }
    
    private void UpdateMySqlConnectionString() =>
        SetUrl($"server={GetHost()};port={GetPort()};database={GetDbName()};uid={GetUser()};pwd={GetStarsPassword()};");


    private void UpdateSqlServerConnectionString() =>
        SetUrl(GetAuthentication() is AuthenticationType.UserAndPassword
            ? $"Server={GetHost()};Database={GetDbName()};User Id={GetUser()};Password={GetStarsPassword()};"
            : $"Server={GetHost()};Database={GetDbName()};Trusted_Connection=True");

    private void UpdatePostgreSqlConnectionString() =>
        SetUrl($"Host={GetHost()};Port={GetPort()};Database={GetDbName()};Username={GetUser()};Password={GetStarsPassword()};");

    private void UpdateSqliteConnectionString() =>
        SetUrl($"Data Source={GetFilename()};");

    // Try connect
    private async void TestBtn_OnClick(object sender, RoutedEventArgs e)
    {
        bool isConnected;
        var url = MyRegex().Replace(GetUrl(), $"Password={GetEncodedPassword()};");
        
        switch (GetDataSource())
        {
            case DatabaseType.MySql:
                isConnected = await Database.TryConnectMySql(url);
                break;
            
            case DatabaseType.SqlServer:
                isConnected = await Database.TryConnectSqlServer(url);
                break;
            
            case DatabaseType.PostgreSql:
                isConnected = await Database.TryConnectPostgres(url);
                break;
            
            default:
            case DatabaseType.Sqlite:
                isConnected = await Database.TryConnectSqlite(url);
                break;
        }

        if (isConnected)
            MessageBox.Show("Connection established successfully!", "Connection state");
    }

    private async void CopyBtn_OnClick(object sender, RoutedEventArgs e)
    {
        Clipboard.SetText(MyRegex().Replace(GetUrl(), $"Password={GetEncodedPassword()};"));
        CopyBtn.Content = "SAVED";
        await Task.Delay(2000);
        CopyBtn.Content = "COPY";
    }

    [GeneratedRegex(@"Password=\*+;")]
    private static partial Regex MyRegex();
}