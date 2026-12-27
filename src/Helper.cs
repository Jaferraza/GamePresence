using System;
using System.Diagnostics;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;
[assembly: AssemblyTitle("Game Presence session")]
[assembly: AssemblyDescription("Local timer for Game Presence")]
class Helper {
    [STAThread]
    static int Main(string[] args) {
        try {
            if(args.Length!=3)return 1;
            int ms=int.Parse(args[1]);
            using(var parent=Process.GetProcessById(int.Parse(args[0]))) {
                if(ms<0 || parent.StartTime>Process.GetCurrentProcess().StartTime)return 1;
                var clock=Stopwatch.StartNew();
                Application.EnableVisualStyles();
                using(var form=new Form())
                using(var timer=new Timer()){
                    form.Text=args[2]+" | Game Presence";
                    form.FormBorderStyle=FormBorderStyle.FixedSingle;
                    form.MaximizeBox=false;
                    form.StartPosition=FormStartPosition.Manual;
                    form.ClientSize=new Size(340,112);
                    var area=Screen.PrimaryScreen.WorkingArea;
                    form.Location=new Point(area.Right-form.Width-18,area.Bottom-form.Height-18);
                    form.BackColor=Color.FromArgb(39,43,73);
                    form.ForeColor=Color.White;
                    form.Font=new Font("Segoe UI",10);
                    form.ShowIcon=false;
                    var title=new Label{Text=args[2],Font=new Font("Segoe UI",11,FontStyle.Bold),AutoEllipsis=true,Left=18,Top=14,Width=300,Height=23,UseMnemonic=false};
                    var time=new Label{Left=18,Top=48,Width=208,Height=24,ForeColor=Color.FromArgb(255,202,148)};
                    var bar=new Panel{Left=18,Top=89,Width=304,Height=5,BackColor=Color.FromArgb(57,62,102)};
                    var progress=new Panel{Height=5,BackColor=Color.FromArgb(255,202,148)};
                    bar.Controls.Add(progress);bar.Visible=ms>0;
                    var stop=new Button{Text="Stop",Left=238,Top=42,Width=84,Height=32,FlatStyle=FlatStyle.Flat,BackColor=Color.FromArgb(229,150,174),ForeColor=Color.FromArgb(25,28,53)};
                    stop.FlatAppearance.BorderSize=0;
                    stop.Click+=delegate{form.Close();};
                    form.Controls.AddRange(new Control[]{title,time,bar,stop});
                    timer.Interval=200;
                    timer.Tick+=delegate{
                        if(parent.HasExited || (ms>0 && clock.ElapsedMilliseconds>=ms)){form.Close();return;}
                        var t=ms==0?clock.Elapsed:TimeSpan.FromMilliseconds(ms-clock.ElapsedMilliseconds);
                        time.Text=string.Format("{0:00}:{1:00}:{2:00}  {3}",(long)t.TotalHours,t.Minutes,t.Seconds,ms==0?"elapsed":"remaining");
                        progress.Width=ms==0?304:(int)(304L*clock.ElapsedMilliseconds/ms);
                        parent.Refresh();
                        if(parent.MainWindowHandle==IntPtr.Zero && form.Visible)form.Hide();
                        else if(parent.MainWindowHandle!=IntPtr.Zero && !form.Visible)form.Show();
                    };
                    timer.Start();
                    Application.Run(form);
                }
            }
            return 0;
        }catch{return 1;}
    }
}
