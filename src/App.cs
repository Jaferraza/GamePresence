using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Diagnostics;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using System.Windows.Markup;
using System.Windows.Media;
using Forms=System.Windows.Forms;
[assembly: AssemblyTitle("Game Presence")]
[assembly: AssemblyVersion("1.1.1.0")]

partial class App {
    Window win;
    Forms.NotifyIcon tray;
    readonly string file;
    readonly Preferences prefs;
    readonly System.Collections.Generic.List<Game> games=Game.Read();
    Session session;
    readonly DispatcherTimer tick=new DispatcherTimer();
    string query="";
    const string Accent="#FFCA94", Muted="#393E66";
    bool narrow;
    int lastWidth=-1,lastPhase=-2;
    void Sky(){
        var image=Get<Image>("Sky");
        int width=Math.Max(160,(int)image.ActualWidth/2);
        int phase=session==null||session.Duration==0?-1:Math.Min(24,(int)(session.Clock.ElapsedMilliseconds*24/session.Duration));
        if(lastWidth==width && lastPhase==phase)return;
        image.Source=Dusk.Draw(width,phase);
        lastWidth=width; lastPhase=phase;
    }
    void Layout(){
        Sky();
        double width=Get<Image>("Sky").ActualWidth;
        bool compact=width<635;
        L("TitleText").FontSize=width<460?31:width<610?40:48;
        var search=Get<Border>("SearchWell");
        Grid.SetRow(search,compact?1:0);Grid.SetColumn(search,compact?0:1);Grid.SetColumnSpan(search,compact?2:1);
        search.HorizontalAlignment=compact?HorizontalAlignment.Stretch:HorizontalAlignment.Right;
        search.Width=compact?double.NaN:Math.Min(348,width-345);
        search.MaxWidth=compact?double.PositiveInfinity:348;
        search.Margin=compact?new Thickness(0,7,0,0):new Thickness(14,0,0,0);
        var options=Get<StackPanel>("Options");
        var fields=Get<StackPanel>("Fields");
        Grid.SetRow(fields,compact?1:0);
        fields.Margin=compact?new Thickness(0,6,0,0):new Thickness(0);
        fields.Height=36;
        options.Margin=new Thickness(0,0,!compact&&prefs.Timed?165:0,0);
        L("LengthLabel").Visibility=width<360?Visibility.Collapsed:Visibility.Visible;
        if(narrow!=compact){narrow=compact;Refresh();UpdateTime();}
    }
    T Get<T>(string name) where T:class {return (T)win.FindName(name);}
    Button B(string n){return Get<Button>(n);}
    TextBlock L(string n){return Get<TextBlock>(n);}
    TextBox Box(string n){return Get<TextBox>(n);}
    ListBox Rows {get{return Get<ListBox>("Rows");}}
    static Brush Paint(string hex){return (Brush)new BrushConverter().ConvertFromString(hex);}
    void Save(){
        try {prefs.Save(file);}
        catch(Exception e){L("Note").Text="Settings could not be saved. "+e.Message;}
    }
    static string[] palette={"#8261CA","#237B73","#AD556A","#4574BE","#966333","#476C98","#865185","#416F54"};
    void Refresh(){
        var result=Game.Filter(games,prefs,query).Select(g=>{
            bool star=prefs.Stars.Contains(g.Name), running=session!=null && session.Game==g;
            bool seen=prefs.Seen.Contains(g.Name), missed=prefs.Missed.Contains(g.Name);
            var words=g.Name.Split(new[]{' ',':','-'},StringSplitOptions.RemoveEmptyEntries);
            string initials=(words.Length>1?words[0].Substring(0,1)+words[1][0]:g.Name.Substring(0,Math.Min(2,g.Name.Length))).ToUpperInvariant();
            return new {
                Game=g,g.Name,g.Icon,g.Available,FavoriteLabel=(star?"Remove favorite ":"Favorite ")+g.Name,Initials=initials,Tint=palette[(g.Name.GetHashCode()&int.MaxValue)%palette.Length],
                Star=star?"★":"☆", StarColor=star?"#FFCA94":"#ACAFCD",
                Status=!g.Available?"Unavailable":seen?"Recognized":missed?"No match":"",
                OptionsLabel="Discord detection for "+g.Name,
                Color=!g.Available?"#CDD0DD":seen?"#72DFBE":missed?"#FFA4A9":"#B3BBDA",
                Tip=g.Available?"Record Discord detection":"No supported Windows executable for this game",
                Action=running?"Stop":"Start",CanStart=g.Available&&(session==null||running),
                Play=running?"\uE71A":"\uE768",
                LaunchLabel=(running?"Stop ":"Start ")+g.Name,
                Ink=running?"#191C35":"#F5F4FF",
                ButtonColor=running?"#E596AE":g.Available?Muted:"Transparent"
            };
        }).ToList();
        Rows.ItemsSource=result;
        L("Count").Text=result.Count+(result.Count==1?" game":" games");
        L("Empty").Text=result.Count>0?"":query.Trim()!=""?"No matches here. Try a shorter name or search the library.":prefs.Filter=="Favorites"?"Select a star in Library to add a favorite.":"Start a game from the library to see it here.";
        L("Hint").Visibility=query==""?Visibility.Visible:Visibility.Hidden;
        B("Clear").Visibility=query==""?Visibility.Hidden:Visibility.Visible;
        foreach(string n in new[]{"Library","Favorites","Recent"}) {
            B(n).Background=Paint(n==prefs.Filter?"#393E66":"Transparent");
            B(n).Foreground=Paint(n==prefs.Filter?Accent:"#CFD0E9");
        }
        Get<Grid>("Setup").Visibility=session==null?Visibility.Visible:Visibility.Collapsed;
        Get<DockPanel>("Running").Visibility=session!=null?Visibility.Visible:Visibility.Collapsed;
    }
    void Mode(bool timed) {
        prefs.Timed=timed;
        L("Note").Text="";
        B("Unlimited").Background=Paint(timed?Muted:Accent);
        B("Custom").Background=Paint(timed?Accent:Muted);
        Get<StackPanel>("Fields").IsEnabled=timed;
        Get<StackPanel>("Fields").Visibility=timed?Visibility.Visible:Visibility.Collapsed;
        B("Unlimited").Foreground=Paint(timed?"#F5F4FF":"#191C35");
        B("Custom").Foreground=Paint(timed?"#191C35":"#F5F4FF");
        Layout();
    }
    bool Duration(){
        int h,m;
        if(!int.TryParse(Box("Hours").Text,out h) || !int.TryParse(Box("Minutes").Text,out m) || h<0 || h>99 || m<0 || m>59 || h+m==0) return false;
        prefs.Minutes=h*60+m;return true;
    }
    ContextMenu ResultMenu(Game game){
        var menu=new ContextMenu{Background=Paint("#272B49"),Foreground=Paint("#F5F4FF"),BorderBrush=Paint("#7771D8")};
        menu.Items.Add(new MenuItem{Header="Discord detection",IsEnabled=false,Foreground=Paint("#CFD0E9")});
        foreach(var label in new[]{"Recognized","No match","Clear result"}){
            if(label=="Clear result" && !prefs.Seen.Contains(game.Name) && !prefs.Missed.Contains(game.Name))continue;
            var item=new MenuItem{Header=label,FontFamily=win.FontFamily,Foreground=Paint("#F5F4FF")};
            item.Click+=delegate{
                prefs.Seen.Remove(game.Name);prefs.Missed.Remove(game.Name);
                if(label=="Recognized") prefs.Seen.Add(game.Name);
                if(label=="No match") prefs.Missed.Add(game.Name);
                Save();Refresh();
            };
            menu.Items.Add(item);
        }
        return menu;
    }
    void RowClick(object sender,RoutedEventArgs args){
        var button=args.OriginalSource as Button;
        if(button==null||button.DataContext==null)return;
        var g=(Game)button.DataContext.GetType().GetProperty("Game").GetValue(button.DataContext,null);
        switch((string)button.Tag){
            case "Star":
                if(!prefs.Stars.Remove(g.Name))prefs.Stars.Add(g.Name);
                Save();Refresh();break;
            case "Status":
                var menu=ResultMenu(g);
                menu.PlacementTarget=button;
                menu.Placement=System.Windows.Controls.Primitives.PlacementMode.Bottom;
                menu.IsOpen=true;
                break;
            case "Launch":if(session==null)Start(g);else if(session.Game==g)Stop("Session stopped.");break;
        }
    }
    void Start(Game game){
        if(prefs.Timed&&!Duration()){L("Note").Text="Choose 1 minute to 99 h 59 min. Minutes must be between 0 and 59.";return;}
        try{session=new Session(game,prefs.Timed?prefs.Minutes*60000:0);}
        catch(Exception e){L("Note").Text="Could not start the local helper. "+e.Message;return;}
        prefs.Remember(game.Name);
        L("Active").Text=game.Name;
        L("Note").Text="Check Registered Games in Discord, then use the game’s ••• menu to save the result.";
        Save();Refresh();UpdateTime();
    }
    static string Format(TimeSpan t){return string.Format("{0:00}:{1:00}:{2:00}",(long)t.TotalHours,t.Minutes,t.Seconds);}
    void UpdateTime(){
        if(session==null)return;
        if(session.Ended){Stop(session.Duration>0 && session.Clock.ElapsedMilliseconds>=session.Duration?"Timer finished.":"Session ended.");return;}
        Sky();string elapsed=Format(session.Clock.Elapsed);
        L("Time").ToolTip=session.Duration>0?"Target time "+Format(TimeSpan.FromMilliseconds(session.Duration)):"Unlimited";
        L("Time").Text=elapsed+(session.Duration>0&&!narrow?" / "+Format(TimeSpan.FromMilliseconds(session.Duration)):"");
        tray.Text=elapsed+"  "+session.Game.Name.Substring(0,Math.Min(session.Game.Name.Length,46));
    }
    void Stop(string note){
        if(session!=null)session.Dispose();
        session=null;Sky();tray.Text="Game Presence";Refresh();
        L("Note").Text=note;
    }
    void DiscordStatus(){
        bool found=false;
        foreach(var process in Process.GetProcessesByName("Discord")){found=true;process.Dispose();}
        L("Discord").Text=found?"Discord is open":"Discord is closed";
        Get<System.Windows.Shapes.Ellipse>("Online").Fill=Paint(found?"#89E4CD":"#FFCA94");
    }
    void Restore(){win.Show();win.WindowState=WindowState.Normal;win.Activate();}
    App(bool isolated){
        file=isolated?Path.GetFullPath(@"work\ui.xml"):Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"GamePresence","preferences.xml");
        prefs=isolated?new Preferences():Preferences.Load(file);
        using(var s=Assembly.GetExecutingAssembly().GetManifestResourceStream("window"))win=(Window)XamlReader.Load(s);
        tray=new Forms.NotifyIcon{Icon=System.Drawing.Icon.ExtractAssociatedIcon(Assembly.GetExecutingAssembly().Location),Text="Game Presence",Visible=true};
        tray.DoubleClick+=delegate{Restore();};
        var menu=new Forms.ContextMenuStrip();
        menu.Items.Add("Open Game Presence",null,delegate{Restore();});
        menu.Items.Add("Stop session",null,delegate{Stop("Session stopped.");});
        menu.Items.Add("Exit",null,delegate{win.Close();});tray.ContextMenuStrip=menu;
        B("Tray").Click+=delegate{win.Hide();};
        win.StateChanged+=delegate{if(win.WindowState==WindowState.Minimized)win.Hide();};
        win.Closed+=delegate{tick.Stop();if(session!=null)session.Dispose();Duration();Save();tray.Dispose();};
        foreach(var name in new[]{"Library","Favorites","Recent"}){
            B(name).Click+=delegate{prefs.Filter=name;Box("Search").Clear();Save();Refresh();if(Rows.Items.Count>0)Rows.ScrollIntoView(Rows.Items[0]);};
        }
        Box("Search").TextChanged+=delegate{query=Box("Search").Text;Refresh();if(Rows.Items.Count>0)Rows.ScrollIntoView(Rows.Items[0]);};
        B("Clear").Click+=delegate{Box("Search").Clear();Box("Search").Focus();};
        win.PreviewKeyDown+=(o,e)=>{if(e.Key==Key.F && Keyboard.Modifiers==ModifierKeys.Control){Box("Search").Focus();Box("Search").SelectAll();e.Handled=true;}};
        Rows.AddHandler(Button.ClickEvent,new RoutedEventHandler(RowClick));
        B("Unlimited").Click+=delegate{Mode(false);Save();};
        B("Custom").Click+=delegate{Mode(true);Save();};
        Box("Hours").Text=(prefs.Minutes/60).ToString();Box("Minutes").Text=(prefs.Minutes%60).ToString("00");
        B("Stop").Click+=delegate{Stop("Session stopped.");};
        win.SizeChanged+=delegate{Layout();};Mode(prefs.Timed);Refresh();DiscordStatus();
        int count=0;
        tick.Interval=TimeSpan.FromMilliseconds(400);
        tick.Tick+=delegate{UpdateTime();if(++count%15==0)DiscordStatus();};
        tick.Start();
    }
    [STAThread] static int Main(){
#if UI_CHECK
        bool isolated=true;
#else
        bool isolated=false;
#endif
        using(var single=new Mutex(false,isolated?"Local\\GamePresencePreview":"Local\\GamePresenceMain")){
            try{if(!single.WaitOne(0)){MessageBox.Show("Game Presence is already running. Open it from the system tray.");return 0;}}catch(AbandonedMutexException){}
            try{
                System.Net.ServicePointManager.SecurityProtocol=System.Net.SecurityProtocolType.Tls12;
                var ui=new Application();
                var app=new App(isolated);
#if UI_CHECK
                {
                    var wait=new DispatcherTimer{Interval=TimeSpan.FromSeconds(4)};
                    wait.Tick+=delegate{wait.Stop();app.CheckInterface();};
                    app.win.ContentRendered+=delegate{wait.Start();};
                }
#endif
                return ui.Run(app.win);
            }catch(Exception e){
#if UI_CHECK
                File.WriteAllText(@"work\ui-error.txt",e.ToString());
#else
                MessageBox.Show(e.Message,"Game Presence");
#endif
                return 1;
            }
        }
    }
}
