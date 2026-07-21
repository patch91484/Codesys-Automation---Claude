using Codesys_Automation.User_Controls;
using System;
using System.Reflection;
using System.Collections.Generic;
using System.Diagnostics;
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
using System.Text.RegularExpressions;

// The Blank Page item template is documented at https://go.microsoft.com/fwlink/?LinkId=234238

namespace Codesys_Automation.Views
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class IO_Mapping : Page
    {
        private Main_Layout mainLayout;
        private List<ParentControl> tagList = new List<ParentControl>();
        public IO_Mapping()
        {
            this.InitializeComponent();
            mainLayout = Main_Layout.CurrentInstance;
            
        }

        public void Refresh()
        {
            Canvas canvas = mainLayout.canvas;
            tagList.Clear();

            foreach (var element in canvas.Children)
            {
                if (element is ParentControl parent)
                {
                    tagList.Add(parent);
                }
            }

            List<Tuple<string, string>> addresses = new List<Tuple<string, string>>();

            foreach (ParentControl parent in tagList)
            {
                addresses.AddRange(GetProperties(parent.customControl, parent.TagName));
            }

            Tags.Text = "";

            //Sort the list
            addresses.Sort(new CustomComparer());

            PrintAddresses(addresses);

        }

        private List<Tuple<string,string>> GetProperties(object obj, string eqName)
            {
                List<Tuple<string,string>> addresses = new List<Tuple<string,string>>();
                Type type = obj.GetType();
                PropertyInfo[] properties = type.GetProperties();

                foreach (PropertyInfo property in properties)
                {
                    string propertyName = eqName + "." + property.Name;
                    if (propertyName.Split(".")[propertyName.Split(".").Length - 1].Contains("_") && !propertyName.EndsWith("Pct_In")) { propertyName = ReplaceLastUnderscoreWithDot(propertyName); }
                    object propertyValue = property.GetValue(obj);

                if (propertyValue != null)
                {
                    if (!propertyName.EndsWith("TagName") && !propertyName.EndsWith("Comment")) 
                    {
                        addresses.Add(new Tuple<string, string>(propertyName, propertyValue.ToString()));
                    } 
                }
            }
                return addresses;
            }

        private void PrintAddresses(List<Tuple<string,string>> addresses)
        {
            string currentCard = "";
            string nextCard;
            string prefix = mainLayout.prefix;
            List<string> ifsInputs = new List<string>();
            List<string> ifsOutputs = new List<string>();

            foreach (Tuple<string,string> address in addresses)
            {
                if (address.Item2.Contains('_'))
                {
                    nextCard = address.Item2.Split("_")[address.Item2.Split("_").Length - 2];

                    if (nextCard != currentCard)
                    {
                        string node;
                        if (address.Item2.Split('_').Length == 2)
                        {
                            node = "";
                        }
                        else
                        {
                            node = address.Item2.Split('_')[0];
                        }
                        if (nextCard.StartsWith("I"))
                        {
                            Tags.Text += $"\n\n// {node} Input Card " + nextCard.Replace("I", "") + "\n";
                        }
                        else if (nextCard.StartsWith("O"))
                        {
                            Tags.Text += $"\n\n// {node} Output Card " + nextCard.Replace("O", "") + "\n";
                        }
                        else if (nextCard.StartsWith("AI"))
                        {
                            Tags.Text += $"\n\n// {node} Analog Input Card " + nextCard.Replace("AI", "") + "\n";
                        }
                    }

                    if (address.Item2.Contains("AI"))
                    {
                        if (address.Item2.StartsWith("N"))
                        {
                            Tags.Text += $"GVL.{prefix}{address.Item1}:=Scale_0_100(RawIn:=WORD_TO_INT({address.Item2}));\n";
                        }
                        else
                        {
                            Tags.Text += $"GVL.{prefix}{address.Item1}:=Scale_0_100(RawIn:={address.Item2});\n"; 
                        }

                    }
                    else if (address.Item2.Contains("O"))
                    {
                        Tags.Text += $"{address.Item2}:=GVL.{prefix}{address.Item1};\n";
                    }
                    else
                    {
                        Tags.Text += $"GVL.{prefix}{address.Item1}:={address.Item2};\n";

                    }
                    currentCard = address.Item2.Split("_")[address.Item2.Split("_").Length - 2]; 
                }
                else
                {
                    string tagName = address.Item1.Split('.')[0];
                    string comment = GetCommentFromTagName(tagName);
                    

                    switch (address.Item2)
                    {
                        case "PSTX LegTwinMtr":
                            Tags.Text += $"\n\n// {comment}\n";
                            Tags.Text += $"Map_PSTX_LegTwinMtr(Starter:=GVL.{prefix}{tagName}, InputsMtr1:={tagName}Mtr1Status[0], InputsMtr2:={tagName}Mtr2Status[0], AmmMtr1:={tagName}Mtr1Amm[0], AmmMtr2:={tagName}Mtr2Amm[0], StatusMtr1:= {tagName}Mtr1.xInitDone, StatusMtr2:= {tagName}Mtr2.xInitDone, OutputsMtr1 => {tagName}Mtr1Cmd[0], OutputsMtr2 => {tagName}Mtr2Cmd[0]);\n";
                            break;

                        case "PSTX Conv":
                            Tags.Text += $"\n\n// {comment}\n";
                            Tags.Text += $"Map_PSTX_Conv(Starter:=GVL.{prefix}{tagName}, Inputs:={tagName}Status[0], Amm:={tagName}Amm[0], Status:={tagName}.xInitDone, Outputs=>{tagName}Cmd[0]);\n";
                            break;

                        case "C445 Conv":
                            Tags.Text += $"\n\n// {comment}\n";
                            Tags.Text += $"Map_C445_Conv(Starter:=GVL.{prefix}{tagName}, Inputs:={tagName}Status[0], Amm:={tagName}Amm[0], Status:={tagName}.xInitDone, Outputs=>{tagName}Cmd[0]);\n";
                            break;

                        case "DG1 Conv":
                            Tags.Text += $"\n\n// {comment}\n";
                            Tags.Text += $"Map_DG1_Conv(Starter:=GVL.{prefix}{tagName}, Inputs:={tagName}Status[0], Amm:={tagName}Amm[0], Status:={tagName}.xInitDone, Outputs=>{tagName}Cmd[0]);\n";
                            break;

                        case "PSTX Fans":
                            int numOfFans = GetNumOfFansFromTagName(tagName);
                            for (int i = 0; i < numOfFans; i++)
                            {
                                Tags.Text += $"\n\n// {comment} Bottom Fan {i+1}\n";
                                Tags.Text += $"Map_PSTX_Fan(Starter:=GVL.{prefix}{tagName}.BtFn{i+1}, Inputs:={tagName}BtFn{i+1}Status[0], Status:={tagName}BtFn{i+1}.xInitDone, Outputs=>{tagName}BtFn{i+1}Cmd[0]);";
                            }
                            break;

                        case "C445 Fans":
                            int numOfFans2 = GetNumOfFansFromTagName(tagName);
                            for (int i = 0; i < numOfFans2; i++)
                            {
                                Tags.Text += $"\n\n// {comment} Bottom Fan {i + 1}\n";
                                Tags.Text += $"Map_C445_Fan(Starter:=GVL.{prefix}{tagName}.BtFn{i + 1}, Inputs:={tagName}BtFn{i+1}Status[0], Status:={tagName}BtFn{i + 1}.xInitDone, Outputs=>{tagName}BtFn{i + 1}Cmd[0]);";
                            }
                            break;

                        case "DG1 Fans":
                            int numOfFans3 = GetNumOfFansFromTagName(tagName);
                            for (int i = 0; i < numOfFans3; i++)
                            {
                                Tags.Text += $"\n\n// {comment} Bottom Fan {i + 1}\n";
                                Tags.Text += $"Map_DG1_Fan(Starter:=GVL.{prefix}{tagName}.BtFn{i + 1}, Inputs:={tagName}BtFn{i+1}Status[0], Ref:={tagName}BtFn{i+1}FrqRef[0], Status:={tagName}BtFn{i + 1}.xInitDone, Outputs=>{tagName}BtFn{i + 1}Cmd[0]), Cmd=>{tagName}BtFn{i+1}FrqCmd[0];";
                            }
                            break;

                        //case "IFS":
                        //    int node = GetNodeFromTagName(tagName);
                        //    string ifsInput = $"GVL.{prefix}{tagName}.Amm:=(WORD_TO_REAL(IFS_Inputs_1[{node * 2}])/100)*3;\n";
                        //    ifsInputs.Add(ifsInput);
                        //    string ifsOutput = $"IFS_Outputs_1[{node}].0:=GVL.{prefix}{tagName}.Opn;\nIFS_Outputs_1[{node}].1:= GVL.{prefix}{tagName}.Cls;\n";
                        //    ifsOutputs.Add(ifsOutput);
                        //    break;
                    }
                    if (address.Item1.EndsWith("Node") && address.Item2 != "0")
                    {
                        string node = GetNodeFromTagName (tagName).ToString();
                        int slot = GetSlotFromTagName (tagName);
                        if (slot*2 >= 32)
                        {
                            slot = slot - 16;
                            node = node + "_2";
                        }
                        string ifsInput = $"GVL.{prefix}{tagName}.Amm:=(WORD_TO_REAL(IFS_Inputs_{node}[{slot * 2}])/100)*3;\n";
                        ifsInputs.Add(ifsInput);
                        string ifsOutput = $"IFS_Outputs_{node}[{slot}].0:=GVL.{prefix}{tagName}.Opn;\nIFS_Outputs_{node}[{slot}].1:= GVL.{prefix}{tagName}.Cls;\n";
                        ifsOutputs.Add(ifsOutput);
                    }
                }
            }
            if (ifsInputs.Any())
            {
                Tags.Text += "\n\n// Gate Mapping IFS Gateway Inputs\n";
                foreach (string input in ifsInputs)
                {
                    Tags.Text += input;
                }
            }
            if (ifsOutputs.Any())
            {
                Tags.Text += "\n\n// Gate Mapping IFS Gateway Outputs\n";
                foreach (string output in ifsOutputs)
                {
                    Tags.Text += output;
                }
            }
        }

        private string GetCommentFromTagName(string tagName)
        {
            foreach (ParentControl parent in tagList)
            {
                if (parent.TagName == tagName)
                {
                    return parent.customControl.Comment;
                }
            }
            return null;
        }

        private int GetNumOfFansFromTagName(string tagName)
        {
            foreach (ParentControl parent in tagList)
            {
                if (parent.TagName == tagName && parent.customControl is Tank tank)
                {
                    return tank.NumOfFans;
                }
            }
            return 0;
        }
        private int GetNodeFromTagName(string tagName)
        {
            foreach (ParentControl parent in tagList)
            {
                if (parent.TagName == tagName)
                {
                    Type type = parent.customControl.GetType();
                    PropertyInfo prop = type.GetProperty("Node");
                    if (prop != null)
                    {
                        int node = (int)prop.GetValue(parent.customControl);
                        return node;
                    }
                }
            }
            return 0;
        }
        private int GetSlotFromTagName(string tagName)
        {
            foreach (ParentControl parent in tagList)
            {
                if (parent.TagName == tagName)
                {
                    Type type = parent.customControl.GetType();
                    PropertyInfo prop = type.GetProperty("Slot");
                    if (prop != null)
                    {
                        int node = (int)prop.GetValue(parent.customControl);
                        return node;
                    }
                }
            }
            return 0;
        }
        static string ReplaceLastUnderscoreWithDot(string input)
        {
            int lastUnderscoreIndex = input.LastIndexOf('_');

            if (lastUnderscoreIndex >= 0)
            {
                string part1 = input.Substring(0, lastUnderscoreIndex);
                string part2 = input.Substring(lastUnderscoreIndex + 1);
                return part1 + "." + part2;
            }
            else
            {
                return input;
            }
        }
    }
}
