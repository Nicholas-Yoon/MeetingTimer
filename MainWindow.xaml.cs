using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
namespace MeetingTimer;
public partial class MainWindow : Window {
 record Preset(string Name,int H,int M,int S){public long Limit=>H*3600L+M*60L+S;}
 Preset[] presets=Enumerable.Range(0,10).Select(i=>new Preset("Setting "+(i+1),0,i==0?15:0,0)).ToArray();
 int current=0;
 Preset Active=>presets[current];
 readonly Stopwatch watch=new();
 readonly DispatcherTimer tick=new(){Interval=TimeSpan.FromMilliseconds(50)};
 public MainWindow(){InitializeComponent();tick.Tick+=(_,_)=>Render();tick.Start();Render();}
 string Format(long t){if(Active.H>0||t>=3600)return $"{t/3600:00}:{t/60%60:00}:{t%60:00}";if(Active.M>0||t>=60)return $"{t/60:00}:{t%60:00}";return $"{t:00} s";}
 void Render(){PresetName.Text=$"{Active.Name} ({current+1}/10)";Clock.Text=Format((long)watch.Elapsed.TotalSeconds);Clock.Foreground=watch.Elapsed.TotalSeconds>=Active.Limit?Brushes.Red:Brushes.White;Target.Text="Target "+Format(Active.Limit);StartButton.Content=watch.IsRunning?"Pause":watch.ElapsedTicks>0?"Resume":"Start";}
 void StartPause(object sender,RoutedEventArgs e){if(watch.IsRunning)watch.Stop();else watch.Start();Render();}
 void Reset(object sender,RoutedEventArgs e){watch.Reset();Render();}
 void Next(object sender,RoutedEventArgs e){watch.Reset();for(int i=1;i<=10;i++){int n=(current+i)%10;if(presets[n].Limit>0){current=n;break;}}Render();}
 void ToggleTop(object sender,RoutedEventArgs e){Topmost=Pin.IsChecked==true;}
 void CloseWindow(object sender,RoutedEventArgs e)=>Close();
 void DragWindow(object sender,MouseButtonEventArgs e){if(e.ChangedButton==MouseButton.Left&&!e.Handled&&e.ButtonState==MouseButtonState.Pressed)DragMove();}
 void Settings(object sender,RoutedEventArgs e){
 var dialog=new Window{Title="Timer settings",Width=540,Height=480,Owner=this,WindowStartupLocation=WindowStartupLocation.CenterOwner,ResizeMode=ResizeMode.CanResize,Topmost=Topmost};
 var panel=new StackPanel{Margin=new Thickness(16)};dialog.Content=new ScrollViewer{Content=panel,VerticalScrollBarVisibility=ScrollBarVisibility.Auto};
 var fields=new TextBox[10,4];
 Grid Row(){var g=new Grid{Margin=new Thickness(0,3,0,3)};foreach(double w in new[]{32,1,65,65,65})g.ColumnDefinitions.Add(new ColumnDefinition{Width=w==1?new GridLength(1,GridUnitType.Star):new GridLength(w)});panel.Children.Add(g);return g;}
 void Put(Grid g,UIElement el,int c){Grid.SetColumn(el,c);g.Children.Add(el);}
 var header=Row();string[] labels={"No.","Name","HH","MM","SS"};for(int j=0;j<5;j++)Put(header,new TextBlock{Text=labels[j]},j);
 for(int i=0;i<10;i++){var row=Row();Put(row,new TextBlock{Text=(i+1).ToString(),VerticalAlignment=VerticalAlignment.Center},0);var p=presets[i];string[] vals={p.Name,p.H.ToString(),p.M.ToString(),p.S.ToString()};for(int j=0;j<4;j++){fields[i,j]=new TextBox{Text=vals[j],Margin=new Thickness(2),MinHeight=24};Put(row,fields[i,j],j+1);}}
 panel.Children.Add(new TextBlock{Text="Zero duration = unused. Settings reset on exit.",Margin=new Thickness(0,8,0,0)});
 var apply=new Button{Content="Apply",Margin=new Thickness(0,12,0,0),IsDefault=true};panel.Children.Add(apply);
 apply.Click+=(_,_)=>{var next=new Preset[10];for(int i=0;i<10;i++){if(!int.TryParse(fields[i,1].Text,out int a)||!int.TryParse(fields[i,2].Text,out int b)||!int.TryParse(fields[i,3].Text,out int c)||a<0||a>99||b<0||b>59||c<0||c>59){MessageBox.Show(dialog,"Invalid time in setting "+(i+1));return;}string name=fields[i,0].Text.Trim();next[i]=new Preset(name.Length==0?"Setting "+(i+1):name,a,b,c);}if(!next.Any(p=>p.Limit>0)){MessageBox.Show(dialog,"Enable at least one timer.");return;}presets=next;if(Active.Limit==0)current=Array.FindIndex(presets,p=>p.Limit>0);watch.Reset();Render();dialog.Close();};dialog.ShowDialog();}
}