using System;
using System.Linq;
using System.IO;
using System.Threading;
class LibraryChecks {
    static void Check(bool ok,string label) {
        if(!ok) throw new Exception(label);
        Console.WriteLine("PASS "+label);
    }
    static void Main(){
        var list=Game.Read();
        Check(list.Count==320 && list.Select(g=>g.Name.ToUpperInvariant()).Distinct().Count()==320,"unique catalog");
        Check(list.Count(g=>g.Available)==303 && list.Where(g=>g.Available).All(g=>g.Relative.EndsWith(".exe")&&!g.Relative.Contains("..")&&!Path.IsPathRooted(g.Relative)),"Windows paths");
        var p=new Preferences();
        Check(Game.Filter(list,p,"  StArDeW vALLEy ").Single().Name=="Stardew Valley","search");
        p.Seen.Add("Stardew Valley");p.Missed.Add("Minecraft");p.Stars.Add("Stardew Valley");p.Filter="Favorites";
        Check(Game.Filter(list,p,"").Single().Name=="Stardew Valley","favorites");
        foreach(var g in list)p.Remember(g.Name);
        p.Remember("Stardew Valley");p.Filter="Recent";p.Timed=true;p.Minutes=75;
        string file=Path.GetFullPath(@"work\sample.xml");
        p.Save(file);p.Save(file);p=Preferences.Load(file);
        Check(p.Recent.Count==20 && Game.Filter(list,p,"").First().Name=="Stardew Valley" && p.Timed && p.Minutes==75 && p.Stars.Count==1 && p.Seen.Single()=="Stardew Valley" && p.Missed.Single()=="Minecraft","recent and settings");
        var mock=new Game{Name="Sample",Relative="checks/presence-sample.exe"};
        using(var session=new Session(mock,0)){
            Thread.Sleep(750);
            Check(!session.Ended && session.Clock.ElapsedMilliseconds>=700,"unlimited session");
            session.Dispose();Check(session.Ended,"stop");
        }
        using(var session=new Session(mock,1500)){
            Check(SpinWait.SpinUntil(()=>session.Ended,6000) && session.Clock.ElapsedMilliseconds>=1450,"auto stop");
        }
        try {using(var s=new Session(list.First(g=>!g.Available),0)){} throw new Exception("allowed unsupported");}
        catch(ArgumentException){Console.WriteLine("PASS unsupported");}
    }
}
