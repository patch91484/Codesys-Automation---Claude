using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Navigation;
using Codesys_Automation.User_Controls;
using System.Reflection;

// The Blank Page item template is documented at https://go.microsoft.com/fwlink/?LinkId=234238

namespace Codesys_Automation.Views
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class Aeration : Page
    {
        private Main_Layout mainLayout;
        private List<ParentControl> tagList = new List<ParentControl>();
        string prefix;
        public Aeration()
        {
            this.InitializeComponent();
            mainLayout = Main_Layout.CurrentInstance;
        }

        public void Refresh()
        {
            Canvas canvas = mainLayout.canvas;
            tagList.Clear();
            Tags.Text = "PROGRAM Aeration\nVAR\n";
            Logic.Text = "";
            prefix = mainLayout.prefix;

            foreach (var element in canvas.Children)
            {
                if (element is ParentControl parent)
                {
                    if (parent.customControl is Tank || parent.customControl is Fan)
                    {
                        tagList.Add(parent);
                    }
                }
            }

            tagList.Sort(new ParentControlComparer());

            foreach (ParentControl parent in tagList)
            {
                string tagName = parent.TagName;

                if (parent.customControl is Fan fan)
                {
                    Tags.Text += $"\t{tagName}: FanFB;\n";
                    Logic.Text += $"\n\n// {parent.customControl.Comment}\n";
                    Logic.Text += $"{tagName}(FanIn:=GVL.{prefix}{tagName}, AlrmRst:=GVL.{prefix}AlrmRst);\n";
                    Logic.Text += mainLayout.GetOptionsFromParent(fan).Result;
                    if (fan.FanType == "PSTX" || fan.FanType == "C445" || fan.FanType == "DG1")
                    {
                        Logic.Text += $"GVL.{prefix}{tagName}.Options.EnblAuto := FALSE;\n";
                        Logic.Text += $"GVL.{prefix}{tagName}.Options.EnblStatus := TRUE;\n";
                        Logic.Text += $"GVL.{prefix}{tagName}.Options.EnblOLdTrp := TRUE;\n";
                    }
                }
                else if (parent.customControl is Tank tank)
                {
                    Tags.Text += $"\t{tagName}: TankFB;\n";
                    Logic.Text += $"\n\n// {parent.customControl.Comment}\n";
                    Logic.Text += $"{tagName}(TankIn:=GVL.{prefix}{tagName}, AlrmRst:=GVL.{prefix}AlrmRst, Enbl:=TkFnsGlbEnbl);\n";
                    Logic.Text += $"GVL.{prefix}{tagName}.NumOfFans := {tank.NumOfFans};\n";
                    for (int i = 1; i <= tank.NumOfFans; i++)
                    {
                        Logic.Text += $"// Fan {i}\n";
                        if (tank.FanType == "PSTX Fans" || tank.FanType == "C445 Fans" || tank.FanType == "DG1 Fans")
                        {
                            Logic.Text += $"GVL.{prefix}{tagName}.BtFn{i}.Options.EnblAuto := TRUE;\n";
                            Logic.Text += $"GVL.{prefix}{tagName}.BtFn{i}.Options.EnblOLdTrp := TRUE;\n";
                            Logic.Text += $"GVL.{prefix}{tagName}.BtFn{i}.Options.EnblStatus := TRUE;\n";
                        }
                        else
                        {
                            Type objectType = tank.GetType();
                            PropertyInfo[] properties = objectType.GetProperties();
                            foreach (PropertyInfo property in properties)
                            {
                                object value = property.GetValue(tank);
                                if (value != null)
                                {
                                    string strValue = value.ToString();

                                    if (!string.IsNullOrEmpty(strValue))
                                    {
                                        string propertyName = property.Name;

                                        if (propertyName == $"BtFn{i}_BrAux")
                                        {
                                            Logic.Text += $"GVL.{prefix}{tagName}BtFn{i}.Options.EnblBrAux := TRUE;\n";
                                        }
                                        else if (propertyName == $"BtFn{i}_BrTrp")
                                        {
                                            Logic.Text += $"GVL.{prefix}{tagName}BtFn{i}.Options.EnblBrTrp := TRUE;\n";
                                        }
                                        else if (propertyName == $"BtFn{i}_OLdTrp")
                                        {
                                            Logic.Text += $"GVL.{prefix}{tagName}BtFn{i}.Options.EnblOLdTrp := TRUE;\n";
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            Tags.Text += "\tTkFnsGlbEnbl: BOOL:=TRUE;\n";
            Tags.Text += "END_VAR";
        }
    }
}
