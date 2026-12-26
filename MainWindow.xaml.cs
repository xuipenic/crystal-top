using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.Wpf;
using Microsoft.Win32;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace CrystalTop;

public partial class MainWindow : Window
{
    private int hunger = 20, happiness = 100;
    private readonly Brush panel = new SolidColorBrush(Color.FromRgb(13, 29, 65));
    private readonly Brush panel2 = new SolidColorBrush(Color.FromRgb(20, 45, 96));
    private readonly Brush muted = new SolidColorBrush(Color.FromRgb(169, 189, 232));
    private readonly SolidColorBrush accent = new(Color.FromRgb(35, 151, 255));
    private WebView2? browser;
    private TextBox? browserAddress;
    private TextBlock? browserStatus;
    private bool browserReady;
    private Task? browserInitialization;
    private Uri? pendingBrowserUri;
    private bool gameMode;
    private bool alternateTheme;
    private readonly string appFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "CRYSTAL top");

    public MainWindow()
    {
        InitializeComponent();
        ShowHome();
    }

    private TextBlock Txt(string text, double size=14, bool bold=false, Brush? color=null) =>
        new() { Text=text, FontSize=size, FontWeight=bold?FontWeights.Bold:FontWeights.Normal,
            Foreground=color ?? Brushes.White, TextWrapping=TextWrapping.Wrap, Margin=new Thickness(0,3,0,3) };

    private Border Card(UIElement child, Thickness? padding=null) =>
        new() { Background=panel, BorderBrush=new SolidColorBrush(Color.FromRgb(35,75,145)),
            BorderThickness=new Thickness(1), CornerRadius=new CornerRadius(20),
            Padding=padding ?? new Thickness(18), Child=child, Margin=new Thickness(0,0,10,10) };

    private Button Btn(string text, RoutedEventHandler click)
    {
        var b = new Button { Content=text, Padding=new Thickness(13,9,13,9), Margin=new Thickness(4),
            Background=panel2, Foreground=Brushes.White, BorderBrush=new SolidColorBrush(Color.FromRgb(39,91,166)),
            BorderThickness=new Thickness(1), Cursor=System.Windows.Input.Cursors.Hand, FontSize=13 };
        b.Click += click; return b;
    }

    private StackPanel Page(string title, string subtitle)
    {
        var root = new StackPanel();
        root.Children.Add(Card(new StackPanel { Children={ Txt(title,25,true), Txt(subtitle,13,false,muted) } }));
        PageHost.Content = new ScrollViewer { VerticalScrollBarVisibility=ScrollBarVisibility.Auto, Content=root };
        return root;
    }

    private Border DashboardCard(string title, string subtitle, UIElement content)
    {
        var stack = new StackPanel();
        stack.Children.Add(Txt(title,19,true));
        stack.Children.Add(Txt(subtitle,12,false,muted));
        stack.Children.Add(new Border { Height=1, Background=new SolidColorBrush(Color.FromRgb(38,70,125)), Margin=new Thickness(0,9,0,12) });
        stack.Children.Add(content);
        return Card(stack, new Thickness(17));
    }

    private void AppSearch_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
    {
        if(e.Key!=System.Windows.Input.Key.Enter)return;
        var query=AppSearch.Text.Trim().ToLowerInvariant();
        if(query.Contains("брауз") || query.Contains("интернет"))ShowBrowser();
        else if(query.Contains("кот") || query.Contains("питом"))ShowCat();
        else if(query.Contains("телефон"))ShowPhone();
        else if(query.Contains("настрой"))ShowSettings();
        else if(query.Contains("о программ"))ShowAbout();
        else if(query.Contains("замет"))OpenNotes();
        else if(query.Contains("калькуля"))OpenCalculator();
        else if(query.Length>0)MessageBox.Show("Раздел не найден. Попробуй: браузер, телефон, котик, настройки, заметки или калькулятор.","Поиск CRYSTAL top");
        e.Handled=true;
    }

    private void Profile_Click(object sender, RoutedEventArgs e) => ShowAbout();

    private void Nav_Click(object sender, RoutedEventArgs e)
    {
        switch ((sender as Button)?.Tag?.ToString())
        {
            case "home": ShowHome(); break;
            case "browser": ShowBrowser(); break;
            case "phone": ShowPhone(); break;
            case "cat": ShowCat(); break;
            case "settings": ShowSettings(); break;
            case "about": ShowAbout(); break;
        }
    }

    private void ShowHome()
    {
        PageTitle.Text="Главная";
        var grid=new Grid();
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width=new GridLength(1.15,GridUnitType.Star) });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width=new GridLength(1,GridUnitType.Star) });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width=new GridLength(.62,GridUnitType.Star) });
        grid.RowDefinitions.Add(new RowDefinition { Height=new GridLength(1.12,GridUnitType.Star) });
        grid.RowDefinitions.Add(new RowDefinition { Height=new GridLength(.88,GridUnitType.Star) });

        var browserBody=new StackPanel();
        var address=new TextBox { Text="Введи адрес или запрос и нажми Enter", Padding=new Thickness(13), FontSize=14,
            Background=new SolidColorBrush(Color.FromRgb(17,42,87)), Foreground=Brushes.White, BorderBrush=accent, Margin=new Thickness(0,8,0,12) };
        address.KeyDown += (_,e) => { if(e.Key==System.Windows.Input.Key.Enter){ShowBrowser();NavigateBrowser(address.Text);} };
        browserBody.Children.Add(address);
        var shortcuts=new UniformGrid { Columns=4, Margin=new Thickness(0,5,0,12) };
        foreach(var item in new[]{("Google","https://www.google.com"),("YouTube","https://www.youtube.com"),("Discord","https://discord.com/app"),("GitHub","https://github.com")})
            shortcuts.Children.Add(Btn("🌐\n"+item.Item1,(_,_)=>{ShowBrowser();NavigateBrowser(item.Item2);}));
        browserBody.Children.Add(shortcuts);
        var openBrowser=Btn("⚡  Открыть браузер",(_,_)=>ShowBrowser());
        openBrowser.HorizontalAlignment=HorizontalAlignment.Center;
        browserBody.Children.Add(openBrowser);
        var browserCard=DashboardCard("🌐  Crystal Browser","Встроенный браузер с поиском и навигацией",browserBody);
        Grid.SetColumn(browserCard,0); Grid.SetRow(browserCard,0); grid.Children.Add(browserCard);

        var phoneBody=new Grid();
        phoneBody.ColumnDefinitions.Add(new ColumnDefinition { Width=new GridLength(1,GridUnitType.Star) });
        phoneBody.ColumnDefinitions.Add(new ColumnDefinition { Width=new GridLength(1.1,GridUnitType.Star) });
        var phoneFrame=new Border { Background=new SolidColorBrush(Color.FromRgb(3,10,28)), BorderBrush=new SolidColorBrush(Color.FromRgb(91,119,224)),
            BorderThickness=new Thickness(3), CornerRadius=new CornerRadius(28), Padding=new Thickness(12), Margin=new Thickness(8), MinHeight=210 };
        var phoneContent=new StackPanel { VerticalAlignment=VerticalAlignment.Center };
        phoneContent.Children.Add(Txt(DateTime.Now.ToString("HH:mm"),34,true));
        phoneContent.Children.Add(Txt(DateTime.Now.ToString("dd MMMM"),12,false,muted));
        phoneContent.Children.Add(Txt("💎",50,true));
        phoneContent.Children.Add(Txt("●  ●  ●",12,false,muted));
        phoneFrame.Child=phoneContent;
        phoneBody.Children.Add(phoneFrame);
        var phoneApps=new StackPanel { VerticalAlignment=VerticalAlignment.Center };
        phoneApps.Children.Add(Btn("📝  Заметки",(_,_)=>OpenNotes()));
        phoneApps.Children.Add(Btn("🖼  Галерея",(_,_)=>OpenGallery()));
        phoneApps.Children.Add(Btn("⚙  Настройки",(_,_)=>ShowSettings()));
        phoneApps.Children.Add(Btn("▣  Калькулятор",(_,_)=>OpenCalculator()));
        phoneApps.Children.Add(Btn("Открыть телефон",(_,_)=>ShowPhone()));
        Grid.SetColumn(phoneApps,1); phoneBody.Children.Add(phoneApps);
        var phoneCard=DashboardCard("▣  Crystal Phone","Твой виртуальный смартфон",phoneBody);
        Grid.SetColumn(phoneCard,1); Grid.SetRow(phoneCard,0); grid.Children.Add(phoneCard);

        var systemBody=new StackPanel();
        systemBody.Children.Add(Txt($"▮   Процессор: {Environment.ProcessorCount} потоков",14,true));
        systemBody.Children.Add(Txt($"▦   Операционная система: {Environment.OSVersion.Version}",12,false,muted));
        systemBody.Children.Add(Txt($"∿   Версия .NET: {Environment.Version}",12,false,muted));
        systemBody.Children.Add(new Border { Height=1, Background=new SolidColorBrush(Color.FromRgb(38,70,125)), Margin=new Thickness(0,12,0,12) });
        systemBody.Children.Add(Txt("◉   Приложение запущено",14,true));
        var systemCard=DashboardCard("▣  Система","Информация об устройстве",systemBody);
        Grid.SetColumn(systemCard,2); Grid.SetRow(systemCard,0); grid.Children.Add(systemCard);

        var catBody=new Grid();
        catBody.ColumnDefinitions.Add(new ColumnDefinition { Width=new GridLength(1,GridUnitType.Star) });
        catBody.ColumnDefinitions.Add(new ColumnDefinition { Width=new GridLength(1,GridUnitType.Star) });
        var catVisual=new StackPanel { VerticalAlignment=VerticalAlignment.Center, HorizontalAlignment=HorizontalAlignment.Center };
        catVisual.Children.Add(Txt("ฅ^•ﻌ•^ฅ",54,true,new SolidColorBrush(Color.FromRgb(180,211,255))));
        catVisual.Children.Add(Txt("Кристалл ждёт тебя!",12,false,muted));
        catBody.Children.Add(catVisual);
        var catControls=new StackPanel { VerticalAlignment=VerticalAlignment.Center };
        catControls.Children.Add(Txt($"🍽  Сытость: {hunger}%",13,true));
        catControls.Children.Add(new ProgressBar { Minimum=0,Maximum=100,Value=hunger,Height=10,Margin=new Thickness(0,4,0,12),Foreground=new SolidColorBrush(Color.FromRgb(168,72,255)) });
        catControls.Children.Add(Txt($"🙂  Настроение: {happiness}%",13,true));
        catControls.Children.Add(new ProgressBar { Minimum=0,Maximum=100,Value=happiness,Height=10,Margin=new Thickness(0,4,0,12),Foreground=new SolidColorBrush(Color.FromRgb(35,218,126)) });
        var catButtons=new UniformGrid { Columns=2 };
        catButtons.Children.Add(Btn("🐟 Покормить",(_,_)=>{hunger=Math.Min(100,hunger+20);happiness=Math.Min(100,happiness+5);ShowHome();}));
        catButtons.Children.Add(Btn("🎮 Играть",(_,_)=>{happiness=Math.Min(100,happiness+15);hunger=Math.Max(0,hunger-5);ShowHome();}));
        catButtons.Children.Add(Btn("🐾 Открыть котика",(_,_)=>ShowCat()));
        catButtons.Children.Add(Btn("⭐ Питомцы",(_,_)=>ShowCat()));
        catControls.Children.Add(catButtons);
        Grid.SetColumn(catControls,1); catBody.Children.Add(catControls);
        var catCard=DashboardCard("🐾  Crystal Cat","Поиграй и ухаживай за питомцем",catBody);
        Grid.SetColumn(catCard,0); Grid.SetRow(catCard,1); grid.Children.Add(catCard);

        var newsBody=new StackPanel();
        newsBody.Children.Add(Txt("💎  Добро пожаловать в CRYSTAL top!",17,true));
        newsBody.Children.Add(Txt("Твои приложения, браузер и питомец — в одном месте.",13,false,muted));
        newsBody.Children.Add(Txt("BLUE EDITION  •  Версия 0.3",11,true,new SolidColorBrush(Color.FromRgb(56,174,255))));
        var newsCard=DashboardCard("★  Новости","Обновления приложения",newsBody);
        Grid.SetColumn(newsCard,1); Grid.SetRow(newsCard,1); grid.Children.Add(newsCard);

        var quickBody=new StackPanel();
        quickBody.Children.Add(Btn("🚀  Открыть очистку Windows",(_,_)=>OpenWindowsSettings("ms-settings:storagesense")));
        quickBody.Children.Add(Btn(gameMode?"🎮  Выключить игровой режим":"🎮  Включить игровой режим",(_,_)=>ToggleGameMode()));
        quickBody.Children.Add(Btn("☀  Оформление",(_,_)=>ShowSettings()));
        quickBody.Children.Add(Btn("ⓘ  О компьютере",(_,_)=>ShowAbout()));
        var quickCard=DashboardCard("Быстрые действия","Полезные инструменты",quickBody);
        Grid.SetColumn(quickCard,2); Grid.SetRow(quickCard,1); grid.Children.Add(quickCard);

        PageHost.Content=new ScrollViewer { VerticalScrollBarVisibility=ScrollBarVisibility.Auto, HorizontalScrollBarVisibility=ScrollBarVisibility.Auto, Content=grid };
    }

    private async void ShowBrowser()
    {
        PageTitle.Text="Crystal Browser";
        var root=Page("Crystal Browser","Сайты открываются прямо внутри CRYSTAL top.");
        var toolbar=new DockPanel { LastChildFill=true, Margin=new Thickness(0,0,0,8) };
        var address=new TextBox { Text="https://duckduckgo.com", Padding=new Thickness(10), Background=panel2, Foreground=Brushes.White, BorderBrush=accent, FontSize=14, VerticalContentAlignment=VerticalAlignment.Center };
        browserAddress=address;
        address.KeyDown+=(_,e)=>{if(e.Key==System.Windows.Input.Key.Enter)NavigateBrowser(address.Text);};
        var go=Btn("Перейти",(_,_)=>NavigateBrowser(address.Text)); DockPanel.SetDock(go,Dock.Right); toolbar.Children.Add(go); toolbar.Children.Add(address);
        var actions=new StackPanel { Orientation=Orientation.Horizontal };
        actions.Children.Add(Btn("← Назад",(_,_)=>{if(browser?.CoreWebView2?.CanGoBack==true)browser.GoBack();}));
        actions.Children.Add(Btn("Вперёд →",(_,_)=>{if(browser?.CoreWebView2?.CanGoForward==true)browser.GoForward();}));
        actions.Children.Add(Btn("↻ Обновить",(_,_)=>browser?.Reload()));
        actions.Children.Add(Btn("⌂ Домой",(_,_)=>NavigateBrowser("https://duckduckgo.com")));
        actions.Children.Add(Btn("＋ Новая вкладка",(_,_)=>{ShowBrowser();}));
        root.Children.Add(actions);
        root.Children.Add(toolbar);
        browserStatus=Txt("Подключаем браузер…",12,false,muted);
        root.Children.Add(browserStatus);
        if(browser is null)
        {
            browser=new WebView2 { MinHeight=500, Height=560, DefaultBackgroundColor=System.Drawing.Color.FromArgb(8,18,42) };
            browser.NavigationCompleted+=(_,_)=>{if(browser.Source!=null && browserAddress!=null)browserAddress.Text=browser.Source.ToString();if(browserStatus!=null)browserStatus.Text="Готово";};
            browser.CoreWebView2InitializationCompleted+=(_,e)=>{if(!e.IsSuccess && browserStatus!=null)browserStatus.Text="Ошибка WebView2: "+e.InitializationException?.Message;};
        }
        // A WPF control can only belong to one visual parent.
        if(browser.Parent is Border previousHost) previousHost.Child=null;
        root.Children.Add(Card(browser,new Thickness(4)));
        if(!browserReady)
        {
            browserStatus.Text="Запускаем встроенный браузер…";
            browserInitialization ??= InitializeBrowserAsync();
            try { await browserInitialization; }
            catch(Exception ex)
            {
                browserStatus.Text="Не удалось запустить браузер. Проверь Microsoft Edge WebView2 Runtime. "+ex.Message;
                browserInitialization=null;
            }
        }
    }

    private async Task InitializeBrowserAsync()
    {
        Directory.CreateDirectory(appFolder);
        var userData=Path.Combine(appFolder,"BrowserData");
        var env=await CoreWebView2Environment.CreateAsync(null,userData);
        await browser!.EnsureCoreWebView2Async(env);
        browser.CoreWebView2.Settings.AreDefaultContextMenusEnabled=true;
        browser.CoreWebView2.Settings.IsStatusBarEnabled=true;
        browser.CoreWebView2.Settings.AreDevToolsEnabled=false;
        browserReady=true;
        if(browserStatus!=null)browserStatus.Text="Браузер готов";
        browser.Source=pendingBrowserUri ?? browser.Source ?? new Uri("https://duckduckgo.com");
        pendingBrowserUri=null;
    }

    private void NavigateBrowser(string input)
    {
        if(browser is null)return;
        var value=input.Trim();
        if(string.IsNullOrWhiteSpace(value))return;
        if(!value.Contains("://"))
            value=value.Contains('.') && !value.Contains(' ')? "https://"+value : "https://duckduckgo.com/?q="+Uri.EscapeDataString(value);
        if(Uri.TryCreate(value,UriKind.Absolute,out var uri) && (uri.Scheme=="http"||uri.Scheme=="https"))
        {
            if(!browserReady){pendingBrowserUri=uri;return;}
            browser.Source=uri;
        }
        else if(browserStatus!=null)browserStatus.Text="Введи корректный адрес сайта или поисковый запрос.";
    }

    private void ShowPhone()
    {
        PageTitle.Text="Crystal Phone";
        var root=Page("Crystal Phone","Мини-смартфон с рабочими приложениями.");
        var phone=new Border { Width=360, MinHeight=570, CornerRadius=new CornerRadius(38), BorderThickness=new Thickness(5),
            BorderBrush=accent, Background=new SolidColorBrush(Color.FromRgb(3,9,24)), Padding=new Thickness(20), HorizontalAlignment=HorizontalAlignment.Center };
        var screen=new StackPanel { VerticalAlignment=VerticalAlignment.Stretch };
        screen.Children.Add(Txt(DateTime.Now.ToString("HH:mm"),42,true));
        screen.Children.Add(Txt(DateTime.Now.ToString("dd MMMM yyyy"),13,false,muted));
        screen.Children.Add(Txt("💎",80,true));
        var apps=new UniformGrid { Columns=2 };
        apps.Children.Add(Btn("📝 Заметки",(_,_)=>OpenNotes()));
        apps.Children.Add(Btn("🖼 Галерея",(_,_)=>OpenGallery()));
        apps.Children.Add(Btn("🧮 Калькулятор",(_,_)=>OpenCalculator()));
        apps.Children.Add(Btn("🌐 Браузер",(_,_)=>ShowBrowser()));
        apps.Children.Add(Btn("⚙ Настройки",(_,_)=>ShowSettings()));
        apps.Children.Add(Btn("🐈 Кот",(_,_)=>ShowCat()));
        screen.Children.Add(apps); phone.Child=screen; root.Children.Add(phone);
    }

    private void OpenNotes()
    {
        Directory.CreateDirectory(appFolder);
        var path=Path.Combine(appFolder,"notes.txt");
        var editor=new TextBox { AcceptsReturn=true, TextWrapping=TextWrapping.Wrap, VerticalScrollBarVisibility=ScrollBarVisibility.Auto,
            Text=File.Exists(path)?File.ReadAllText(path):"", Margin=new Thickness(12), FontSize=15, Background=panel, Foreground=Brushes.White };
        var save=Btn("💾 Сохранить заметки",(_,_)=>{File.WriteAllText(path,editor.Text);MessageBox.Show("Заметки сохранены на этом компьютере.","Crystal Notes");});
        var layout=new DockPanel(); DockPanel.SetDock(save,Dock.Bottom);layout.Children.Add(save);layout.Children.Add(editor);
        var w=new Window { Title="Crystal Notes", Width=520, Height=400, Content=layout, Owner=this, WindowStartupLocation=WindowStartupLocation.CenterOwner, Background=new SolidColorBrush(Color.FromRgb(5,11,27)) };
        w.ShowDialog();
    }

    private void OpenGallery()
    {
        var dialog=new OpenFileDialog { Title="Выбери изображение", Filter="Изображения|*.png;*.jpg;*.jpeg;*.bmp;*.gif|Все файлы|*.*" };
        if(dialog.ShowDialog(this)!=true)return;
        try
        {
            var image=new BitmapImage();image.BeginInit();image.UriSource=new Uri(dialog.FileName);image.CacheOption=BitmapCacheOption.OnLoad;image.EndInit();
            var view=new Image { Source=image, Stretch=Stretch.Uniform, Margin=new Thickness(12) };
            new Window { Title="Crystal Gallery", Width=900, Height=650, Owner=this, WindowStartupLocation=WindowStartupLocation.CenterOwner,
                Background=new SolidColorBrush(Color.FromRgb(5,11,27)), Content=view }.ShowDialog();
        }
        catch(Exception ex){MessageBox.Show("Не удалось открыть изображение: "+ex.Message,"Crystal Gallery");}
    }

    private void OpenCalculator()
    {
        var display=new TextBox { Text="0",FontSize=28,Padding=new Thickness(12),IsReadOnly=true,TextAlignment=TextAlignment.Right,Background=panel,Foreground=Brushes.White,Margin=new Thickness(6) };
        var expression="";
        var grid=new UniformGrid { Columns=4 };
        foreach(var key in new[]{"7","8","9","÷","4","5","6","×","1","2","3","−","C","0",".","+","="})
        {
            grid.Children.Add(Btn(key,(_,_)=>{
                if(key=="C"){expression="";display.Text="0";return;}
                if(key=="=")
                {
                    try
                    {
                        var result=Evaluate(expression);display.Text=result.ToString(System.Globalization.CultureInfo.InvariantCulture);expression=display.Text;
                    }
                    catch{display.Text="Ошибка";expression="";}
                    return;
                }
                expression+=key switch{"÷"=>"/","×"=>"*","−"=>"-",_=>key};display.Text=expression;
            }));
        }
        var root=new DockPanel();DockPanel.SetDock(display,Dock.Top);root.Children.Add(display);root.Children.Add(grid);
        new Window { Title="Crystal Calculator",Width=350,Height=470,Owner=this,WindowStartupLocation=WindowStartupLocation.CenterOwner,Background=new SolidColorBrush(Color.FromRgb(5,11,27)),Content=root }.ShowDialog();
    }

    private static double Evaluate(string expression)
    {
        var table=new System.Data.DataTable();
        var result=table.Compute(expression,"");
        return Convert.ToDouble(result,System.Globalization.CultureInfo.InvariantCulture);
    }

    private void ToggleGameMode()
    {
        try
        {
            gameMode=!gameMode;
            Process.GetCurrentProcess().PriorityClass=gameMode?ProcessPriorityClass.AboveNormal:ProcessPriorityClass.Normal;
            MessageBox.Show(gameMode?"Игровой режим включён для CRYSTAL top.":"Игровой режим выключен.","CRYSTAL top");
            ShowHome();
        }
        catch(Exception ex){gameMode=false;MessageBox.Show("Не удалось изменить приоритет процесса: "+ex.Message,"CRYSTAL top");}
    }

    private static void OpenWindowsSettings(string uri)
    {
        try{Process.Start(new ProcessStartInfo(uri){UseShellExecute=true});}
        catch(Exception ex){MessageBox.Show("Не удалось открыть настройки Windows: "+ex.Message);}
    }

    private void ShowCat()
    {
        PageTitle.Text="Crystal Cat";
        new CrystalPetWindow { Owner=this }.ShowDialog();
    }

    private void ShowSettings()
    {
        PageTitle.Text="Настройки";
        var root=Page("Настройки CRYSTAL top","Настрой приложение под себя.");
        root.Children.Add(Card(new StackPanel { Children={
            Txt("Оформление",18,true), Txt("Тема приложения",14,false,muted),
            Btn(alternateTheme?"Переключить на Crystal Blue":"Переключить на Midnight Blue",(_,_)=>{alternateTheme=!alternateTheme;accent.Color=alternateTheme?Color.FromRgb(160,112,255):Color.FromRgb(35,151,255);ShowSettings();}),
            Txt("Данные приложения",18,true), Txt("Заметки и данные Crystal Cat хранятся локально в AppData.",13,false,muted),
            Btn("📂 Открыть папку CRYSTAL top",(_,_)=>{Directory.CreateDirectory(appFolder);Process.Start(new ProcessStartInfo("explorer.exe",appFolder){UseShellExecute=true});}),
            Txt("Браузер",18,true), Txt("Для отображения сайтов используется Microsoft Edge WebView2 Runtime.",13,false,muted),
            Btn("Проверить браузер",(_,_)=>ShowBrowser())
        } }));
    }

    private void ShowAbout()
    {
        PageTitle.Text="О программе";
        var root=Page("CRYSTAL top","Твоё цифровое пространство.");
        root.Children.Add(Card(new StackPanel { Children={
            Txt("💎 CRYSTAL top",30,true), Txt("Версия 0.3 • BLUE EDITION",16,true,accent),
            Txt("Встроенный браузер, виртуальный телефон, заметки, галерея, калькулятор и Crystal Cat.",14,false,muted),
            Btn("🌐 Открыть сайт проекта",(_,_)=>{try{Process.Start(new ProcessStartInfo("https://github.com/xuipenic/crystal-top"){UseShellExecute=true});}catch{}}),
            Btn("📋 Скопировать информацию",(_,_)=>{Clipboard.SetText("CRYSTAL top 0.3 • Windows WPF • .NET 8");MessageBox.Show("Скопировано!");})
        } }));
    }
}