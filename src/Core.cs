using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Diagnostics;
using System.Reflection;
using System.Xml.Serialization;

public class Preferences {
    public List<string> Stars = new List<string>(), Recent = new List<string>(),
        Seen = new List<string>(), Missed = new List<string>();
    public bool Timed;
    public int Minutes = 60;
    public string Filter = "Library";
    public void Remember(string name) {
        Recent.Remove(name);
        Recent.Insert(0,name);
        Recent = Recent.Take(20).ToList();
    }
    public static Preferences Load(string file) {
        try {
            using (var s = File.OpenRead(file))
                return (Preferences)new XmlSerializer(typeof(Preferences)).Deserialize(s);
        } catch { return new Preferences(); }
    }
    public void Save(string file) {
        Directory.CreateDirectory(Path.GetDirectoryName(file));
        using (var s = File.Create(file+".new")) new XmlSerializer(typeof(Preferences)).Serialize(s,this);
        if (File.Exists(file)) File.Replace(file+".new",file,null);
        else File.Move(file+".new",file);
    }
}

public class Game {
    public string Name {get;set;}
    public string Relative, Icon;
    public bool Available {get {return !string.IsNullOrEmpty(Relative);}}
    public static List<Game> Read() {
        var games = new List<Game>();
        using(var r = new StreamReader(Assembly.GetExecutingAssembly().GetManifestResourceStream("games"))) {
            string line;
            while ((line=r.ReadLine()) != null) {
                var s=line.Split('\t');
                games.Add(new Game{Name=s[0],Relative=s.Length>1?s[1]:"", Icon=s.Length>2?"https://cdn.discordapp.com/app-icons/"+s[2]+".png?size=64":null});
            }
        }
        return games;
    }
    public static IEnumerable<Game> Filter(List<Game> games, Preferences p, string search) {
        var items=games.Where(g=>g.Name.IndexOf(search.Trim(),StringComparison.OrdinalIgnoreCase)>=0);
        if(p.Filter=="Favorites") return items.Where(g=>p.Stars.Contains(g.Name));
        if(p.Filter=="Recent") return items.Where(g=>p.Recent.Contains(g.Name)).OrderBy(g=>p.Recent.IndexOf(g.Name));
        return items.OrderBy(g=>g.Name);
    }
}

public sealed class Session : IDisposable {
    public readonly Stopwatch Clock = new Stopwatch();
    public readonly Game Game;
    public readonly int Duration;
    readonly string folder;
    Process child;
    public bool Ended {get{return child==null || child.HasExited;}}
    public Session(Game game, int milliseconds) {
        if(!game.Available || milliseconds < 0 || Path.IsPathRooted(game.Relative)
           || game.Relative.Contains("..") || !game.Relative.EndsWith(".exe"))
            throw new ArgumentException("Unsupported executable path.");
        Game=game;
        Duration=milliseconds;
        folder=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"GamePresence","Sessions","Session-"+Guid.NewGuid().ToString("N"));
        string file=Path.Combine(folder,"steamapps","common",game.Relative.Replace('/','\\'));
        try {
            Directory.CreateDirectory(Path.GetDirectoryName(file));
            using(var input=Assembly.GetExecutingAssembly().GetManifestResourceStream("helper"))
            using(var output=new FileStream(file,FileMode.CreateNew,FileAccess.Write)) input.CopyTo(output);
            child=Process.Start(new ProcessStartInfo(file,Process.GetCurrentProcess().Id+" "+milliseconds+" \""+game.Name.Replace("\"","")+"\"") {
                UseShellExecute=false, CreateNoWindow=true, WorkingDirectory=folder
            });
            Clock.Start();
        } catch { Dispose(); throw; }
    }
    public void Dispose() {
        if(child!=null) {
            if(!child.HasExited) {
                try {child.Kill();} catch(InvalidOperationException) {}
                child.WaitForExit(3000);
            }
            child.Dispose();
            child=null;
        }
        Clock.Stop();
        // Only remove our file and empty directories up to the unique session root.
        try {
            string file=Path.Combine(folder,"steamapps","common",Game.Relative.Replace('/','\\'));
            File.Delete(file);
            for(string dir=Path.GetDirectoryName(file);dir.StartsWith(folder,StringComparison.Ordinal);dir=Path.GetDirectoryName(dir)) {
                if(Directory.Exists(dir)) Directory.Delete(dir,false);
                if(dir==folder) break;
            }
        } catch(IOException) {} catch(UnauthorizedAccessException) {}
    }
}
