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

// The Blank Page item template is documented at https://go.microsoft.com/fwlink/?LinkId=234238

namespace Codesys_Automation.Views
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class GVL : Page
    {
        private Main_Layout mainLayout;
        public GVL()
        {
            this.InitializeComponent();
            mainLayout = Main_Layout.CurrentInstance;
        }

        public void Refresh()
        {
            List<ParentControl> tagList = new List<ParentControl>();
            Canvas canvas = mainLayout.canvas;
            string prefix = mainLayout.prefix;

            foreach (var element in canvas.Children)
            {
                if (element is ParentControl parent)
                {
                    tagList.Add(parent);
                }
            }

            // Sort the list
            tagList.Sort(new ParentControlComparer());

            Tags.Text = "VAR_GLOBAL PERSISTENT\n";

            foreach (ParentControl tag in tagList)
            {

                if (tag.customControl is LegTwinMtr legTwinMtr)
                {
                    Tags.Text += "// " + legTwinMtr.Comment + "\n";
                    Tags.Text += prefix + legTwinMtr.TagName + ": LegTwinMtr;\n";
                }
                else if (tag.customControl is Conv conv)
                {
                    Tags.Text += "// " + conv.Comment + "\n";
                    Tags.Text += prefix + conv.TagName + ": Conv;\n";
                }
                else if (tag.customControl is GateOC gateOC)
                {
                    Tags.Text += "// " + gateOC.Comment + "\n";
                    Tags.Text += prefix + gateOC.TagName + ": GateOC;\n";
                }
                else if (tag.customControl is GateOC4Lmt gateOC4Lmt)
                {
                    Tags.Text += "// " + gateOC4Lmt.Comment + "\n";
                    Tags.Text += prefix + gateOC4Lmt.TagName + ": GateOC4Lmt;\n";
                }
                else if (tag.customControl is GatePct gatePct)
                {
                    Tags.Text += "// " + gatePct.Comment + "\n";
                    Tags.Text += prefix + gatePct.TagName + ": GatePct;\n";
                }
                else if (tag.customControl is GateVFD gateVFD)
                {
                    Tags.Text += "// " + gateVFD.Comment + "\n";
                    Tags.Text += prefix + gateVFD.TagName + ": GateVFD;\n";
                }
                else if (tag.customControl is DstLimits dstLimits)
                {
                    Tags.Text += "// " + dstLimits.Comment + "\n";
                    Tags.Text += prefix + dstLimits.TagName + ": DstLimits;\n";
                }
                else if (tag.customControl is SchlagelDst schlagelDst)
                {
                    Tags.Text += "// " + schlagelDst.Comment + "\n";
                    Tags.Text += prefix + schlagelDst.TagName + ": SchlagelDst;\n";
                }
                else if (tag.customControl is Tank tank)
                {
                    Tags.Text += "// " + tank.Comment + "\n";
                    Tags.Text += prefix + tank.TagName + ": Tank;\n";
                }
                else if (tag.customControl is Fan fan)
                {
                    Tags.Text += "// " + fan.Comment + "\n";
                    Tags.Text += prefix + fan.TagName + ": Fan;\n";
                }
            }

            Tags.Text += "END_VAR\n\n";
            Tags.Text += "VAR_GLOBAL\n";
            Tags.Text += "// Alarm Reset\n";
            Tags.Text += $"{prefix}AlrmRst: BOOL;\n";
            foreach (ParentControl tag in tagList)
            {
                if (tag.customControl is LegTwinMtr || (tag.customControl is Conv && tag.TagName.Contains("Lg")))
                {
                    Tags.Text += "// " + tag.customControl.Comment + " Destination\n";
                    Tags.Text += prefix + tag.TagName + "Dest: String;\n";
                    Tags.Text += "// " + tag.customControl.Comment + " Destination Commodity\n";
                    Tags.Text += prefix + tag.TagName + "DestCom: String;\n";
                }
            }
            Tags.Text += "END_VAR";
        }
    }
}
