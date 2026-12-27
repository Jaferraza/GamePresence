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
    void Test(){
        tick.Stop();
        var root=(FrameworkElement)win.Content;
        var image=new RenderTargetBitmap((int)root.ActualWidth,(int)root.ActualHeight,96,96,PixelFormats.Pbgra32);
        image.Render(root);
        var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(image));
        using(var stream=File.Create(@"work\screen.png"))png.Save(stream);
        if(Rows.Items.Count!=320)throw new Exception("Catalog");
        Box("Search").Text="Stardew";win.UpdateLayout();
        if(Rows.Items.Count!=1)throw new Exception("Search");
        Click(FindButton(Rows,"Star"));Click(B("Favorites"));
        if(Rows.Items.Count!=1 || prefs.Stars[0]!="Stardew Valley")throw new Exception("Favorite");
        Click(B("Custom"));Box("Hours").Text="0";Box("Minutes").Text="60";
        Click(FindButton(Rows,"Launch"));
        if(session!=null)throw new Exception("Invalid duration");
        Box("Minutes").Text="02";
        // Use a test-only filename so the UI test can't publish game activity.
        games.Find(g=>g.Name=="Stardew Valley").Relative="presence-test.exe";
        Click(FindButton(Rows,"Launch"));
        if(session==null || session.Duration!=120000)throw new Exception("Launch "+L("Note").Text);
        Click(B("Tray"));if(win.IsVisible)throw new Exception("Tray");
        Restore();if(!win.IsVisible)throw new Exception("Restore");
        Click(B("Stop"));Click(B("Recent"));
        if(Rows.Items.Count!=1||session!=null)throw new Exception("Stop or recent");
        Click(B("Unlimited"));Click(FindButton(Rows,"Launch"));
        if(session==null||session.Duration!=0)throw new Exception("Unlimited");
        win.Close();
    }
}
