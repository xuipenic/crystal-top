using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Threading;

namespace CrystalTop;

public sealed class CrystalPetWindow : Window
{
    private int hunger=75, happiness=85, energy=80, cleanliness=90, coins=12, level=1, xp=0;
    private readonly string savePath=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"CRYSTAL top","crystal-cat.json");
    private readonly Brush panel=new SolidColorBrush(Color.FromRgb(14,29,62));
    private readonly Brush accent=new SolidColorBrush(Color.FromRgb(53,166,255));
    private readonly TextBlock mood=new() { Text="Мяу! Я Кристалл. Давай дружить!", FontSize=16, Foreground=Brushes.White, TextWrapping=TextWrapping.Wrap, Margin=new Thickness(4,10,4,10) };
    private readonly StackPanel stats=new();
    private readonly TextBlock levelText=new();
    private readonly ProgressBar xpBar=new() { Minimum=0,Maximum=100,Height=9,Foreground=new SolidColorBrush(Color.FromRgb(151,119,255)) };
    private readonly DispatcherTimer timer=new() { Interval=TimeSpan.FromMinutes(1) };

    private sealed class SaveData
    {
        public int Hunger {get;set;}=75; public int Happiness {get;set;}=85; public int Energy {get;set;}=80;
        public int Cleanliness {get;set;}=90; public int Coins {get;set;}=12; public int Level {get;set;}=1;
        public int Xp {get;set;}=0; public DateTime SavedAt {get;set;}=DateTime.Now;
    }

    public CrystalPetWindow()
    {
        Title="CRYSTAL top — Crystal Cat"; Width=760; Height=680; MinWidth=620; MinHeight=580;
        WindowStartupLocation=WindowStartupLocation.CenterOwner; Background=new SolidColorBrush(Color.FromRgb(5,11,27)); Foreground=Brushes.White;
        Load();
        var root=new StackPanel { Margin=new Thickness(24) };
        var cat = new TextBlock { Text="ฅ^•ﻌ•^ฅ",FontSize=76,Foreground=new SolidColorBrush(Color.FromRgb(174,211,255)),HorizontalAlignment=HorizontalAlignment.Center,Cursor=System.Windows.Input.Cursors.Hand };
        cat.MouseLeftButtonUp += (_,_) => { mood.Text="67"; };
        root.Children.Add(cat);
        root.Children.Add(new TextBlock { Text="CRYSTAL CAT",FontSize=23,FontWeight=FontWeights.Bold,Foreground=accent,HorizontalAlignment=HorizontalAlignment.Center });
        levelText.FontSize=14; levelText.Foreground=new SolidColorBrush(Color.FromRgb(177,196,231)); levelText.HorizontalAlignment=HorizontalAlignment.Center; levelText.Margin=new Thickness(0,5,0,3);
        root.Children.Add(levelText); root.Children.Add(xpBar); root.Children.Add(mood);
        var statsCard=new Border { Background=panel,BorderBrush=new SolidColorBrush(Color.FromRgb(39,79,145)),BorderThickness=new Thickness(1),CornerRadius=new CornerRadius(18),Padding=new Thickness(16),Margin=new Thickness(0,8,0,12),Child=stats };
        root.Children.Add(statsCard);
        var actions=new UniformGrid { Columns=3,Margin=new Thickness(0,5,0,10) };
        actions.Children.Add(ActionButton("🐟 Покормить · 2 ◈",()=>Feed()));
        actions.Children.Add(ActionButton("🧶 Поиграть · +3 ◈",()=>Play()));
        actions.Children.Add(ActionButton("💤 Спать",()=>Sleep()));
        actions.Children.Add(ActionButton("🫧 Помыть",()=>Wash()));
        actions.Children.Add(ActionButton("💗 Погладить",()=>Pet()));
        actions.Children.Add(ActionButton("💾 Сохранить",()=>{Save();mood.Text="Прогресс сохранён!";}));
        root.Children.Add(actions);
        root.Children.Add(new TextBlock { Text="Заботься о Кристалле каждый день. Потребности понемногу меняются со временем, а прогресс хранится на этом компьютере.",Foreground=new SolidColorBrush(Color.FromRgb(145,165,204)),TextWrapping=TextWrapping.Wrap,FontSize=12,Margin=new Thickness(4,8,4,0) });
        Content=new ScrollViewer { VerticalScrollBarVisibility=ScrollBarVisibility.Auto,Content=root };
        Refresh();
        timer.Tick+=(_,_)=>{hunger=Math.Max(0,hunger-2);happiness=Math.Max(0,happiness-1);energy=Math.Max(0,energy-1);cleanliness=Math.Max(0,cleanliness-1);Save();Refresh();};
        timer.Start();
        Closed+=(_,_)=>{Save();timer.Stop();};
    }

    private Button ActionButton(string text,Action action)
    {
        var b=new Button { Content=text,Padding=new Thickness(9,13,9,13),Margin=new Thickness(4),Background=new SolidColorBrush(Color.FromRgb(24,48,91)),Foreground=Brushes.White,BorderBrush=new SolidColorBrush(Color.FromRgb(49,104,178)),BorderThickness=new Thickness(1),Cursor=System.Windows.Input.Cursors.Hand };
        b.Click+=(_,_)=>action(); return b;
    }

    private void AddStat(string label,int value,Color color)
    {
        var row=new StackPanel { Margin=new Thickness(0,5,0,7) };
        row.Children.Add(new TextBlock { Text=$"{label}  {value}/100",Foreground=Brushes.White,FontWeight=FontWeights.SemiBold,FontSize=13 });
        row.Children.Add(new ProgressBar { Minimum=0,Maximum=100,Value=value,Height=11,Foreground=new SolidColorBrush(color),Background=new SolidColorBrush(Color.FromRgb(32,46,75)),Margin=new Thickness(0,4,0,0) });
        stats.Children.Add(row);
    }

    private void Refresh()
    {
        stats.Children.Clear();
        AddStat("🍽 Сытость",hunger,Color.FromRgb(255,183,75));
        AddStat("💖 Радость",happiness,Color.FromRgb(255,105,170));
        AddStat("⚡ Энергия",energy,Color.FromRgb(70,183,255));
        AddStat("🫧 Чистота",cleanliness,Color.FromRgb(70,220,190));
        levelText.Text=$"Уровень {level}     •     Монеты: {coins} ◈     •     Опыт: {xp}/100";
        xpBar.Value=xp;
    }

    private void GainXp(int amount)
    {
        xp+=amount;
        if(xp>=100){xp-=100;level++;coins+=10;mood.Text+=$" Новый уровень {level}! +10 монет.";}
    }
    private void Feed()
    {
        if(coins<2){mood.Text="Монеток не хватает. Поиграй со мной, чтобы заработать!";return;}
        coins-=2;hunger=Math.Min(100,hunger+25);happiness=Math.Min(100,happiness+4);GainXp(5);mood.Text="Мрр! Рыбка была очень вкусной!";
        Save();Refresh();
    }
    private void Play()
    {
        if(energy<12){mood.Text="Я устал. Давай сначала посплю!";return;}
        energy-=12;hunger=Math.Max(0,hunger-6);happiness=Math.Min(100,happiness+18);coins+=3;GainXp(12);mood.Text="Ура! Было весело! Ты получил 3 монеты.";
        Save();Refresh();
    }
    private void Sleep(){energy=Math.Min(100,energy+35);happiness=Math.Min(100,happiness+5);mood.Text="Сладких снов... Я восстановил силы!";Save();Refresh();}
    private void Wash(){cleanliness=100;happiness=Math.Min(100,happiness+3);GainXp(4);mood.Text="Теперь я чистенький и пушистый!";Save();Refresh();}
    private void Pet(){happiness=Math.Min(100,happiness+10);GainXp(3);mood.Text="Мур-мур-мур!";Save();Refresh();}

    private void Load()
    {
        try
        {
            if(!File.Exists(savePath))return;
            var data=JsonSerializer.Deserialize<SaveData>(File.ReadAllText(savePath));
            if(data is null)return;
            hunger=data.Hunger;happiness=data.Happiness;energy=data.Energy;cleanliness=data.Cleanliness;coins=data.Coins;level=data.Level;xp=data.Xp;
            var mins=Math.Clamp((int)(DateTime.Now-data.SavedAt).TotalMinutes,0,720);
            hunger=Math.Max(0,hunger-(mins/30)*2);happiness=Math.Max(0,happiness-mins/45);energy=Math.Max(0,energy-mins/60);cleanliness=Math.Max(0,cleanliness-mins/60);
        }
        catch { }
    }
    private void Save()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(savePath)!);
            var data=new SaveData { Hunger=hunger,Happiness=happiness,Energy=energy,Cleanliness=cleanliness,Coins=coins,Level=level,Xp=xp,SavedAt=DateTime.Now };
            File.WriteAllText(savePath,JsonSerializer.Serialize(data));
        }
        catch { }
    }
}