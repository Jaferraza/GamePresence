using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
partial class App {
    static Button FindButton(DependencyObject obj,string tag){
        var button=obj as Button;
        if(button!=null && (string)button.Tag==tag)return button;
        for(int i=0;i<VisualTreeHelper.GetChildrenCount(obj);i++){
            var match=FindButton(VisualTreeHelper.GetChild(obj,i),tag);
            if(match!=null)return match;
        }
        return null;
    }
    void Click(Button b){b.RaiseEvent(new RoutedEventArgs(Button.ClickEvent,b));win.UpdateLayout();}
    void Capture(string filename){
        win.UpdateLayout();
        var root=(FrameworkElement)win.Content;
        var image=new RenderTargetBitmap((int)root.ActualWidth,(int)root.ActualHeight,96,96,PixelFormats.Pbgra32);
        image.Render(root);
        var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(image));
        using(var stream=File.Create(@"work\"+filename+".png"))png.Save(stream);
    }
    void CheckInterface(){
        tick.Stop();
        Capture("screen");
        if(!Box("Search").Focus() || !Box("Search").IsKeyboardFocused)throw new Exception("Keyboard search");
        if(Dusk.Draw(420,0).PixelWidth!=420)throw new Exception("Header");

        win.Width=395;win.Height=680;win.UpdateLayout();
        Layout();Capture("small");
        if(!narrow || Grid.GetRow(Get<Border>("SearchWell"))!=1)throw new Exception("Compact layout");
        if(Rows.Items.Count!=320)throw new Exception("Catalog");
        Box("Search").Text="Stardew";win.UpdateLayout();
        if(Rows.Items.Count!=1)throw new Exception("Search");
        var game=games.Find(g=>g.Name=="Stardew Valley");
        foreach(string label in new[]{"Recognized","No match","Clear result"}){
            var menu=ResultMenu(game);
            var item=(MenuItem)menu.Items[label=="Recognized"?1:label=="No match"?2:3];
            if(!label.Equals(item.Header)) throw new Exception("Wrong result action");
            item.RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent,item));
            win.UpdateLayout();
            var saved=Preferences.Load(file);
            string shown=(string)Rows.Items[0].GetType().GetProperty("Status").GetValue(Rows.Items[0],null);
            if(saved.Seen.Contains(game.Name)!=(label=="Recognized") ||
               saved.Missed.Contains(game.Name)!=(label=="No match") ||
               shown!=(label=="Clear result"?"":label)) throw new Exception("Result persistence");
        }
        if(ResultMenu(game).Items.Count!=3)throw new Exception("Clear action without a result");
        Click(FindButton(Rows,"Star"));Click(B("Favorites"));
        if(Rows.Items.Count!=1 || prefs.Stars[0]!="Stardew Valley")throw new Exception("Favorite");
        Click(B("Custom"));Box("Hours").Text="0";Box("Minutes").Text="60";
        if(!Get<StackPanel>("Fields").IsVisible)throw new Exception("Custom fields");
        Capture("smallCustom");Click(FindButton(Rows,"Launch"));
        if(session!=null)throw new Exception("Invalid duration");
        Box("Minutes").Text="02";
        // Use a neutral filename so the preview can't publish game activity.
        games.Find(g=>g.Name=="Stardew Valley").Relative="presence-sample.exe";
        Click(FindButton(Rows,"Launch"));
        if(session==null || session.Duration!=120000)throw new Exception("Launch "+L("Note").Text);
        Capture("smallRunning");
        win.Width=890;win.Height=790;win.UpdateLayout();Layout();Capture("running");
        if(narrow || !L("Time").Text.Contains(" / 00:02:00"))throw new Exception("Desktop layout");
        Click(B("Tray"));if(win.IsVisible)throw new Exception("Tray");
        Restore();if(!win.IsVisible)throw new Exception("Restore");
        Click(B("Stop"));Click(B("Recent"));
        if(Rows.Items.Count!=1||session!=null)throw new Exception("Stop or recent");
        Click(B("Unlimited"));Click(FindButton(Rows,"Launch"));
        if(session==null||session.Duration!=0)throw new Exception("Unlimited");
        win.Close();
    }
}
