using Microsoft.Web.WebView2.Wpf;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;

namespace CrystalTop;

public partial class MainWindow : Window
{
    private int hunger = 50, happiness = 50;
    private readonly Brush panel = new SolidColorBrush(Color.FromRgb(17,29,53));
    private readonly Brush muted = new SolidColorBrush(Color.FromRgb(145,165,200));
    private readonly Brush accent = new SolidColorBrush(Color.FromRgb(57,139,255));

    public MainWindow()
    {
        InitializeComponent();
        Resources["NavButton"] = MakeNavStyle();
        ShowHome();
    }

    private Style MakeNavStyle()
    {
        var style = new Style(typeof(Button));
        style.Setters.Add(new Setter(Control.ForegroundProperty, Brushes.White));
        style.Setters.Add(new Setter(Control.BackgroundProperty, new SolidColorBrush(Color.FromRgb(26,43,75))));
        style.Setters.Add(new Setter(Control.BorderThicknessProperty, new Thickness(0)));
        style.Setters.Add(new Setter(Control.PaddingProperty, new Thickness(14,11,14,11)));
        style.Setters.Add(new Setter(Control.MarginProperty, new Thickness(0,4,0,4)));
        style.Setters.Add(new Setter(Control.HorizontalContentAlignmentProperty, HorizontalAlignment.Left));
        return style;
    }

    private TextBlock Txt(string text, double size=14, bool bold=false, Brush? color=null) =>
        new() { Text=text, FontSize=size, FontWeight=bold?FontWeights.Bold:FontWeights.Normal,
            Foreground=color ?? Brushes.White, TextWrapping=TextWrapping.Wrap, Margin=new Thickness(0,4,0,4) };

    private Border Card(UIElement child, Thickness? padding=null) =>
        new() { Background=panel, CornerRadius=new CornerRadius(16), Padding=padding ?? new Thickness(20), Child=child, Margin=new Thickness(0,0,0,12) };

    private Button Btn(string text, RoutedEventHandler click)
    {
        var b = new Button { Content=text, Padding=new Thickness(14,10,14,10), Margin=new Thickness(0,5,0,5),
            Background=new SolidColorBrush(Color.FromRgb(26,43,75)), Foreground=Brushes.White,
            BorderBrush=new SolidColorBrush(Color.FromRgb(42,65,104)), BorderThickness=new Thickness(1), Cursor=System.Windows.Input.Cursors.Hand };
        b.Click += click; return b;
    }

    private StackPanel Page(string title, string subtitle)
    {
        var root = new StackPanel();
        root.Children.Add(Card(new StackPanel { Children={ Txt(title,27,true), Txt(subtitle,14,false,muted) } }, new Thickness(24)));
        PageHost.Content = new ScrollViewer { VerticalScrollBarVisibility=ScrollBarVisibility.Auto, Content=root };
        return root;
    }

    private void Nav_Click(object sender, RoutedEventArgs e)
    {
        switch ((sender as Button)?.Tag?.ToString())
        {
            case "home": ShowHome(); break;
            case "browser": ShowBrowser(); break;
            case "phone": ShowPhone(); break;
            case "cat": ShowCat(); break;
        }
    }

    private void ShowHome()
    {
        PageTitle.Text="Главная";
        var root=Page("Всё нужное — в одном месте.","ТВОЁ ЦИФРОВОЕ ПРОСТРАНСТВО • CRYSTAL BLUE");
        var cards=new UniformGrid { Columns=3, Margin=new Thickness(0,4,0,0) };
        cards.Children.Add(Card(new StackPanel { Children={ Txt("🌐",30),Txt("Browser",18,true),Txt("Открывай сайты и ищи информацию.",13,false,muted) } }));
        cards.Children.Add(Card(new StackPanel { Children={ Txt("📱",30),Txt("Phone",18,true),Txt("Виртуальный смартфон с мини-приложениями.",13,false,muted) } }));
        cards.Children.Add(Card(new StackPanel { Children={ Txt("🐈",30),Txt("Cat",18,true),Txt("Заведи котика и заботься о нём.",13,false,muted) } }));
        root.Children.Add(cards);
        root.Children.Add(Card(new StackPanel { Children={ Txt("Версия 0.1 • Первый рабочий релиз",17,true), Txt("Выбери раздел в меню слева. Браузер использует Microsoft Edge WebView2.",13,false,muted) } }));
    }

    private async void ShowBrowser()
    {
        PageTitle.Text="Crystal Browser";
        var root=Page("Интернет — под рукой","Адресная строка, переходы назад и вперёд.");
        var bar=new DockPanel { LastChildFill=true, Margin=new Thickness(0,0,0,10) };
        var address=new TextBox { Text="https://www.bing.com", Padding=new Thickness(10), Background=new SolidColorBrush(Color.FromRgb(11,22,43)), Foreground=Brushes.White, BorderBrush=accent, FontSize=14 };
        WebView2? web=null;
        var go=Btn("Перейти",(_,_)=>Navigate()); DockPanel.SetDock(go,Dock.Right); bar.Children.Add(go);
        bar.Children.Add(address);
        var actions=new StackPanel { Orientation=Orientation.Horizontal };
        void Navigate()
        {
            var value=address.Text.Trim();
            if(string.IsNullOrWhiteSpace(value)) return;
            if(!value.Contains("://")) value=value.Contains('.')?"https://"+value:"https://www.bing.com/search?q="+Uri.EscapeDataString(value);
            if(Uri.TryCreate(value,UriKind.Absolute,out var uri) && web is not null) web.Source=uri;
        }
        var back=Btn("←",(_,_)=>{if(web?.CanGoBack==true)web.GoBack();});
        var forward=Btn("→",(_,_)=>{if(web?.CanGoForward==true)web.GoForward();});
        var reload=Btn("↻",(_,_)=>web?.Reload());
        actions.Children.Add(back); actions.Children.Add(forward); actions.Children.Add(reload); actions.Children.Add(bar);
        root.Children.Add(actions);
        web=new WebView2 { Height=470, DefaultBackgroundColor=System.Drawing.Color.FromArgb(17,29,53) };
        root.Children.Add(Card(web,new Thickness(4)));
        try { await web.EnsureCoreWebView2Async(); web.Source=new Uri("https://www.bing.com"); web.NavigationCompleted+=(_,_)=>{if(web.Source!=null)address.Text=web.Source.ToString();}; }
        catch(Exception ex) { root.Children.Add(Txt("Не удалось запустить WebView2 Runtime: "+ex.Message,12,false,muted)); }
    }

    private void ShowPhone()
    {
        PageTitle.Text="Crystal Phone";
        var root=Page("Crystal Phone","Демонстрационный виртуальный смартфон.");
        var phone=new Border { Width=310, Height=520, CornerRadius=new CornerRadius(36), BorderThickness=new Thickness(5),
            BorderBrush=new SolidColorBrush(Color.FromRgb(85,121,181)), Background=new SolidColorBrush(Color.FromRgb(5,11,22)), Padding=new Thickness(18), HorizontalAlignment=HorizontalAlignment.Center };
        var screen=new StackPanel { VerticalAlignment=VerticalAlignment.Stretch };
        screen.Children.Add(Txt("9:41                                      ● ● ▰",12));
        screen.Children.Add(Txt("Пятница, 25 декабря",13,false,muted));
        screen.Children.Add(Txt("9:41",42));
        var grid=new UniformGrid { Columns=2 };
        grid.Children.Add(Btn("📝 Заметки",(_,_)=>OpenNotes()));
        grid.Children.Add(Btn("🖼️ Галерея",(_,_)=>MessageBox.Show("Галерея появится в следующем обновлении.")));
        grid.Children.Add(Btn("🧮 Калькулятор",(_,_)=>MessageBox.Show("Калькулятор добавим в следующей версии.")));
        grid.Children.Add(Btn("🌐 Браузер",(_,_)=>ShowBrowser()));
        grid.Children.Add(Btn("⚙️ Настройки",(_,_)=>MessageBox.Show("Настройки смартфона появятся позже.")));
        grid.Children.Add(Btn("🐈 Кот",(_,_)=>ShowCat()));
        screen.Children.Add(grid); phone.Child=screen; root.Children.Add(phone);
    }

    private void OpenNotes()
    {
        var editor=new TextBox { AcceptsReturn=true, TextWrapping=TextWrapping.Wrap, VerticalScrollBarVisibility=ScrollBarVisibility.Auto,
            Text="Мои заметки...", Margin=new Thickness(12), FontSize=15 };
        var w=new Window { Title="Crystal Notes", Width=440, Height=340, Content=editor, Owner=this, WindowStartupLocation=WindowStartupLocation.CenterOwner };
        w.ShowDialog();
    }

    private void ShowCat()
    {
        PageTitle.Text="Crystal Cat";
        var root=Page("ฅ^•ﻌ•^ฅ","Твой виртуальный котик по имени Кристалл.");
        var stats=new StackPanel();
        var face=Txt(" ฅ^•ﻌ•^ฅ ",68,true,new SolidColorBrush(Color.FromRgb(169,209,255)));
        face.HorizontalAlignment=HorizontalAlignment.Center; stats.Children.Add(face);
        var mood=Txt("Мяу! Я только появился.",19,true); mood.HorizontalAlignment=HorizontalAlignment.Center; stats.Children.Add(mood);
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
}
