using Microsoft.Web.WebView2.Wpf;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;

namespace CrystalTop;

public partial class MainWindow : Window
{
    private int hunger = 20, happiness = 100;
    private readonly Brush panel = new SolidColorBrush(Color.FromRgb(13, 29, 65));
    private readonly Brush panel2 = new SolidColorBrush(Color.FromRgb(20, 45, 96));
    private readonly Brush muted = new SolidColorBrush(Color.FromRgb(169, 189, 232));
    private readonly Brush accent = new SolidColorBrush(Color.FromRgb(35, 151, 255));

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
        var address=new TextBox { Text="Введите запрос или URL...", Padding=new Thickness(13), FontSize=14,
            Background=new SolidColorBrush(Color.FromRgb(17,42,87)), Foreground=Brushes.White, BorderBrush=accent, Margin=new Thickness(0,8,0,12) };
        browserBody.Children.Add(address);
        var shortcuts=new UniformGrid { Columns=5, Margin=new Thickness(0,5,0,12) };
        foreach(var item in new[]{"🌐\nGoogle","▶\nYouTube","☁\nDiscord","◆\nGitHub","＋\nДобавить"})
            shortcuts.Children.Add(new Border { Background=panel2, CornerRadius=new CornerRadius(12), Margin=new Thickness(3), Padding=new Thickness(5),
                Child=Txt(item,15,true,Brushes.White) });
        browserBody.Children.Add(shortcuts);
        var openBrowser=Btn("⚡  Открыть браузер",(_,_)=>ShowBrowser());
        openBrowser.HorizontalAlignment=HorizontalAlignment.Center;
        browserBody.Children.Add(openBrowser);
        var browserCard=DashboardCard("🌐  Crystal Browser","Быстрый и удобный браузер",browserBody);
        Grid.SetColumn(browserCard,0); Grid.SetRow(browserCard,0); grid.Children.Add(browserCard);

        var phoneBody=new Grid();
        phoneBody.ColumnDefinitions.Add(new ColumnDefinition { Width=new GridLength(1,GridUnitType.Star) });
        phoneBody.ColumnDefinitions.Add(new ColumnDefinition { Width=new GridLength(1.1,GridUnitType.Star) });
        var phoneFrame=new Border { Background=new SolidColorBrush(Color.FromRgb(3,10,28)), BorderBrush=new SolidColorBrush(Color.FromRgb(91,119,224)),
            BorderThickness=new Thickness(3), CornerRadius=new CornerRadius(28), Padding=new Thickness(12), Margin=new Thickness(8), MinHeight=210 };
        var phoneContent=new StackPanel { VerticalAlignment=VerticalAlignment.Center };
        phoneContent.Children.Add(Txt("21:47",34,true));
        phoneContent.Children.Add(Txt(DateTime.Now.ToString("dd MMMM"),12,false,muted));
        phoneContent.Children.Add(Txt("💎",50,true));
        phoneContent.Children.Add(Txt("●  ●  ●",12,false,muted));
        phoneFrame.Child=phoneContent;
        phoneBody.Children.Add(phoneFrame);
        var phoneApps=new StackPanel { VerticalAlignment=VerticalAlignment.Center };
        foreach(var item in new[]{"🖼  Галерея","📝  Заметки","⚙  Настройки","▣  Магазин приложений"})
            phoneApps.Children.Add(Btn(item,(_,_)=>OpenNotes()));
        phoneApps.Children.Add(Btn("Открыть телефон",(_,_)=>ShowPhone()));
        Grid.SetColumn(phoneApps,1); phoneBody.Children.Add(phoneApps);
        var phoneCard=DashboardCard("▣  Crystal Phone","Твой виртуальный смартфон",phoneBody);
        Grid.SetColumn(phoneCard,1); Grid.SetRow(phoneCard,0); grid.Children.Add(phoneCard);

        var systemBody=new StackPanel();
        systemBody.Children.Add(Txt("▮   FPS                         144",15,true));
        systemBody.Children.Add(Txt("▦   RAM                       45%",15,true));
        systemBody.Children.Add(Txt("∿   CPU                        12%",15,true));
        systemBody.Children.Add(new Border { Height=1, Background=new SolidColorBrush(Color.FromRgb(38,70,125)), Margin=new Thickness(0,12,0,12) });
        systemBody.Children.Add(Txt("◉   Интернет",14,true));
        systemBody.Children.Add(Txt("●  Подключён",13,true,new SolidColorBrush(Color.FromRgb(47,225,145))));
        var systemCard=DashboardCard("▣  Система","Состояние устройства",systemBody);
        Grid.SetColumn(systemCard,2); Grid.SetRow(systemCard,0); grid.Children.Add(systemCard);

        var catBody=new Grid();
        catBody.ColumnDefinitions.Add(new ColumnDefinition { Width=new GridLength(1,GridUnitType.Star) });
        catBody.ColumnDefinitions.Add(new ColumnDefinition { Width=new GridLength(1,GridUnitType.Star) });
        var catVisual=new StackPanel { VerticalAlignment=VerticalAlignment.Center, HorizontalAlignment=HorizontalAlignment.Center };
        catVisual.Children.Add(Txt("ฅ^•ﻌ•^ฅ",54,true,new SolidColorBrush(Color.FromRgb(180,211,255))));
        catVisual.Children.Add(Txt("Кристалл отдыхает на подушке",12,false,muted));
        catBody.Children.Add(catVisual);
        var catControls=new StackPanel { VerticalAlignment=VerticalAlignment.Center };
        catControls.Children.Add(Txt($"🍽  Сытость: {hunger}%",13,true));
        catControls.Children.Add(new ProgressBar { Minimum=0,Maximum=100,Value=hunger,Height=10,Margin=new Thickness(0,4,0,12),Foreground=new SolidColorBrush(Color.FromRgb(168,72,255)) });
        catControls.Children.Add(Txt($"🙂  Настроение: {happiness}%",13,true));
        catControls.Children.Add(new ProgressBar { Minimum=0,Maximum=100,Value=happiness,Height=10,Margin=new Thickness(0,4,0,12),Foreground=new SolidColorBrush(Color.FromRgb(35,218,126)) });
        var catButtons=new UniformGrid { Columns=2 };
        catButtons.Children.Add(Btn("🐟 Покормить",(_,_)=>{hunger=Math.Min(100,hunger+20);happiness=Math.Min(100,happiness+5);ShowHome();}));
        catButtons.Children.Add(Btn("🎮 Играть",(_,_)=>{happiness=Math.Min(100,happiness+15);hunger=Math.Max(0,hunger-5);ShowHome();}));
        catButtons.Children.Add(Btn("👕 Костюмы",(_,_)=>MessageBox.Show("Костюмы появятся в следующем обновлении.","CRYSTAL top")));
        catButtons.Children.Add(Btn("⭐ Питомцы",(_,_)=>MessageBox.Show("Коллекция питомцев скоро появится.","CRYSTAL top")));
        catControls.Children.Add(catButtons);
        Grid.SetColumn(catControls,1); catBody.Children.Add(catControls);
        var catCard=DashboardCard("🐾  Crystal Cat","Твой милый котик на рабочем столе",catBody);
        Grid.SetColumn(catCard,0); Grid.SetRow(catCard,1); grid.Children.Add(catCard);

        var newsBody=new StackPanel();
        newsBody.Children.Add(Txt("💎  Добро пожаловать в CRYSTAL top!",17,true));
        newsBody.Children.Add(Txt("Спасибо, что используешь наше приложение! Синяя космическая тема уже здесь.",13,false,muted));
        newsBody.Children.Add(Txt("НОВОЕ  •  Версия 0.2",11,true,new SolidColorBrush(Color.FromRgb(56,174,255))));
        var newsCard=DashboardCard("★  Новости","Последние обновления",newsBody);
        Grid.SetColumn(newsCard,1); Grid.SetRow(newsCard,1); grid.Children.Add(newsCard);

        var quickBody=new StackPanel();
        quickBody.Children.Add(Btn("🚀  Очистка ПК",(_,_)=>MessageBox.Show("Инструмент очистки пока в разработке.","CRYSTAL top")));
        quickBody.Children.Add(Btn("🎮  Игровой режим",(_,_)=>MessageBox.Show("Игровой режим пока демонстрационный.","CRYSTAL top")));
        quickBody.Children.Add(Btn("☀  Оформление",(_,_)=>ShowSettings()));
        quickBody.Children.Add(Btn("ⓘ  О компьютере",(_,_)=>ShowAbout()));
        var quickCard=DashboardCard("Быстрые действия","Инструменты",quickBody);
        Grid.SetColumn(quickCard,2); Grid.SetRow(quickCard,1); grid.Children.Add(quickCard);

        PageHost.Content=new ScrollViewer { VerticalScrollBarVisibility=ScrollBarVisibility.Auto, HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled, Content=grid };
    }

    private async void ShowBrowser()
    {
        PageTitle.Text="Crystal Browser";
        var root=Page("Интернет — под рукой","Введи адрес сайта или поисковый запрос.");
        var bar=new DockPanel { LastChildFill=true, Margin=new Thickness(0,0,0,10) };
        var address=new TextBox { Text="https://www.bing.com", Padding=new Thickness(10), Background=panel2, Foreground=Brushes.White, BorderBrush=accent, FontSize=14 };
        WebView2? web=null;
        void Navigate()
        {
            var value=address.Text.Trim();
            if(string.IsNullOrWhiteSpace(value)) return;
            if(!value.Contains("://")) value=value.Contains('.')?"https://"+value:"https://www.bing.com/search?q="+Uri.EscapeDataString(value);
            if(Uri.TryCreate(value,UriKind.Absolute,out var uri) && web is not null) web.Source=uri;
        }
        var go=Btn("Перейти",(_,_)=>Navigate()); DockPanel.SetDock(go,Dock.Right); bar.Children.Add(go); bar.Children.Add(address);
        var actions=new StackPanel { Orientation=Orientation.Horizontal };
        actions.Children.Add(Btn("←",(_,_)=>{if(web?.CanGoBack==true)web.GoBack();}));
        actions.Children.Add(Btn("→",(_,_)=>{if(web?.CanGoForward==true)web.GoForward();}));
        actions.Children.Add(Btn("↻",(_,_)=>web?.Reload()));
        actions.Children.Add(bar); root.Children.Add(actions);
        web=new WebView2 { Height=520, DefaultBackgroundColor=System.Drawing.Color.FromArgb(8,18,42) };
        root.Children.Add(Card(web,new Thickness(4)));
        try { await web.EnsureCoreWebView2Async(); web.Source=new Uri("https://www.bing.com"); web.NavigationCompleted+=(_,_)=>{if(web.Source!=null)address.Text=web.Source.ToString();}; }
        catch(Exception ex) { root.Children.Add(Txt("Не удалось запустить WebView2 Runtime: "+ex.Message,12,false,muted)); }
    }

    private void ShowPhone()
    {
        PageTitle.Text="Crystal Phone";
        var root=Page("Crystal Phone","Твой виртуальный смартфон.");
        var phone=new Border { Width=330, Height=550, CornerRadius=new CornerRadius(38), BorderThickness=new Thickness(5),
            BorderBrush=accent, Background=new SolidColorBrush(Color.FromRgb(3,9,24)), Padding=new Thickness(20), HorizontalAlignment=HorizontalAlignment.Center };
        var screen=new StackPanel { VerticalAlignment=VerticalAlignment.Stretch };
        screen.Children.Add(Txt(DateTime.Now.ToString("HH:mm"),42,true));
        screen.Children.Add(Txt(DateTime.Now.ToString("dd MMMM yyyy"),13,false,muted));
        screen.Children.Add(Txt("💎",80,true));
        var apps=new UniformGrid { Columns=2 };
        apps.Children.Add(Btn("📝 Заметки",(_,_)=>OpenNotes()));
        apps.Children.Add(Btn("🖼 Галерея",(_,_)=>MessageBox.Show("Галерея появится в следующем обновлении.")));
        apps.Children.Add(Btn("🧮 Калькулятор",(_,_)=>MessageBox.Show("Калькулятор появится позже.")));
        apps.Children.Add(Btn("🌐 Браузер",(_,_)=>ShowBrowser()));
        apps.Children.Add(Btn("⚙ Настройки",(_,_)=>ShowSettings()));
        apps.Children.Add(Btn("🐈 Кот",(_,_)=>ShowCat()));
        screen.Children.Add(apps); phone.Child=screen; root.Children.Add(phone);
    }

    private void OpenNotes()
    {
        var editor=new TextBox { AcceptsReturn=true, TextWrapping=TextWrapping.Wrap, VerticalScrollBarVisibility=ScrollBarVisibility.Auto,
            Text="Мои заметки...", Margin=new Thickness(12), FontSize=15, Background=panel, Foreground=Brushes.White };
        var w=new Window { Title="Crystal Notes", Width=440, Height=340, Content=editor, Owner=this, WindowStartupLocation=WindowStartupLocation.CenterOwner, Background=new SolidColorBrush(Color.FromRgb(5,11,27)) };
        w.ShowDialog();
    }

    private void ShowCat()
    {
        PageTitle.Text="Crystal Cat";
        var root=Page("ฅ^•ﻌ•^ฅ","Твой виртуальный котик по имени Кристалл.");
        var stats=new StackPanel();
        var face=Txt(" ฅ^•ﻌ•^ฅ ",68,true,new SolidColorBrush(Color.FromRgb(169,209,255)));
        face.HorizontalAlignment=HorizontalAlignment.Center; stats.Children.Add(face);
        var mood=Txt("Мяу! Я рад тебя видеть.",19,true); mood.HorizontalAlignment=HorizontalAlignment.Center; stats.Children.Add(mood);
        var hungerText=Txt($"Сытость: {hunger} / 100",14,false,muted);
        var hungerBar=new ProgressBar { Minimum=0,Maximum=100,Value=hunger,Height=10,Margin=new Thickness(0,6,0,14) };
        var happyText=Txt($"Радость: {happiness} / 100",14,false,muted);
        var happyBar=new ProgressBar { Minimum=0,Maximum=100,Value=happiness,Height=10,Margin=new Thickness(0,6,0,14) };
        stats.Children.Add(hungerText);stats.Children.Add(hungerBar);stats.Children.Add(happyText);stats.Children.Add(happyBar);
        void Update(string message){hungerText.Text=$"Сытость: {hunger} / 100";hungerBar.Value=hunger;happyText.Text=$"Радость: {happiness} / 100";happyBar.Value=happiness;mood.Text=message;}
        stats.Children.Add(Btn("🐟 Покормить",(_,_)=>{hunger=Math.Min(100,hunger+20);happiness=Math.Min(100,happiness+5);Update("Мрр! Спасибо за рыбку!");}));
        stats.Children.Add(Btn("🧶 Поиграть",(_,_)=>{happiness=Math.Min(100,happiness+20);hunger=Math.Max(0,hunger-8);Update("Ура! Давай ещё поиграем!");}));
        stats.Children.Add(Btn("💤 Погладить",(_,_)=>{happiness=Math.Min(100,happiness+12);Update("Мур-мур-мур...");}));
        root.Children.Add(Card(stats,new Thickness(24)));
    }

    private void ShowSettings()
    {
        PageTitle.Text="Настройки";
        var root=Page("Настройки CRYSTAL top","Персонализируй приложение.");
        root.Children.Add(Card(new StackPanel { Children={
            Txt("Оформление",18,true), Txt("Тема: Crystal Blue",14,false,muted),
            Btn("Синяя тема активна",(_,_)=>MessageBox.Show("Сейчас используется Crystal Blue.","Настройки")),
            Txt("Запуск и интерфейс",18,true), Txt("Версия приложения: 0.2",14,false,muted)
        } }));
    }

    private void ShowAbout()
    {
        PageTitle.Text="О программе";
        var root=Page("CRYSTAL top","Твоё цифровое пространство.");
        root.Children.Add(Card(new StackPanel { Children={
            Txt("💎 CRYSTAL top",30,true), Txt("Версия 0.2 • BLUE EDITION",16,true,accent),
            Txt("Браузер, виртуальный телефон и Crystal Cat в одном приложении.",14,false,muted)
        } }));
    }
}