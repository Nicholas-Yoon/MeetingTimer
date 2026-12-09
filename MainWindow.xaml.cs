using System.Diagnostics;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
namespace MeetingTimer;
public partial class MainWindow : Window {
 readonly Stopwatch watch = new();
 readonly DispatcherTimer tick = new() { Interval = TimeSpan.FromMilliseconds(50) };
 int h=0,m=15,s=0;
 string Config => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"MeetingTimer","settings.json");
 public MainWindow(){ InitializeComponent(); Load(); tick.Tick += (_,_)=>Render(); tick.Start(); Render(); }
 long Limit => h*3600L+m*60L+s;
 string Format(long t){ if(h>0 || t>=3600) return $"{t/3600:00}:{t/60%60:00}:{t%60:00}"; if(m>0 || t>=60) return $"{t/60:00}:{t%60:00}"; return $"{t:00} s"; }
 void Render(){Clock.Text=Format((long)watch.Elapsed.TotalSeconds); Clock.Foreground=watch.Elapsed.TotalSeconds>=Limit? Brushes.OrangeRed:Brushes.White; Target.Text="Target "+Format(Limit); StartButton.Content=watch.IsRunning?"Pause":watch.ElapsedTicks>0?"Resume":"Start";}
 void StartPause(object sender,RoutedEventArgs e){if(watch.IsRunning)watch.Stop();else watch.Start();Render();}
 void Reset(object sender,RoutedEventArgs e){watch.Reset();Render();}
 void ToggleTop(object sender,RoutedEventArgs e){Topmost=Pin.IsChecked==true;Save();}
 void CloseWindow(object sender,RoutedEventArgs e)=>Close();
 void DragWindow(object sender,MouseButtonEventArgs e){if(e.ChangedButton==MouseButton.Left && e.OriginalSource is not Button && e.OriginalSource is not CheckBox) { if(e.ButtonState==MouseButtonState.Pressed) DragMove(); }}
 void Settings(object sender,RoutedEventArgs e){
 var dialog=new Window{Title="Timer settings",Width=310,Height=230,Owner=this,WindowStartupLocation=WindowStartupLocation.CenterOwner,ResizeMode=ResizeMode.NoResize,Topmost=Topmost};
 var panel=new StackPanel{Margin=new Thickness(16)}; dialog.Content=panel;
 var fields=new TextBox[3]; string[] labels={"Hours (0-99)","Minutes (0-59)","Seconds (0-59)"}; int[] vals={h,m,s};
 for(int i=0;i<3;i++){var row=new DockPanel{Margin=new Thickness(0,4,0,4)}; var label=new TextBlock{Text=labels[i],Width=150};row.Children.Add(label);fields[i]=new TextBox{Text=vals[i].ToString()};row.Children.Add(fields[i]);panel.Children.Add(row);}
 var apply=new Button{Content="Apply",Margin=new Thickness(0,12,0,0),IsDefault=true};panel.Children.Add(apply);
 apply.Click+=(_,_)=>{if(!int.TryParse(fields[0].Text,out int a)||!int.TryParse(fields[1].Text,out int b)||!int.TryParse(fields[2].Text,out int c)||a<0||a>99||b<0||b>59||c<0||c>59||a+b+c==0){MessageBox.Show(dialog,"Enter a valid nonzero duration.");return;}h=a;m=b;s=c;watch.Reset();Save();Render();dialog.Close();};dialog.ShowDialog();}
 void Load(){try{var v=JsonSerializer.Deserialize<int[]>(File.ReadAllText(Config));if(v is {Length:4} && v[0]>=0&&v[0]<=99&&v[1]>=0&&v[1]<=59&&v[2]>=0&&v[2]<=59&&v[0]+v[1]+v[2]>0){h=v[0];m=v[1];s=v[2];Topmost=v[3]!=0;Pin.IsChecked=Topmost;}}catch{}}
 void Save(){try{Directory.CreateDirectory(Path.GetDirectoryName(Config)!);File.WriteAllText(Config,JsonSerializer.Serialize(new[]{h,m,s,Topmost?1:0}));}catch{}}
}