using Codesys_Automation.User_Controls;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Xml.Schema;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.Gaming.Preview.GamesEnumeration;
using Windows.Media.AppBroadcasting;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Navigation;

// The Blank Page item template is documented at https://go.microsoft.com/fwlink/?LinkId=234238

namespace Codesys_Automation.Views
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class Destination_Commodity : Page
    {
        private Main_Layout mainLayout;
        private List<ParentControl> tagList = new List<ParentControl>();
        string prefix;
        string destComTag;
        string destTag;
        public Destination_Commodity()
        {
            this.InitializeComponent();
            mainLayout = Main_Layout.CurrentInstance;
        }

        public void Refresh()
        {
            Canvas canvas = mainLayout.canvas;
            tagList.Clear();
            Logic.Text = "";
            prefix = mainLayout.prefix;

            foreach (var element in canvas.Children)
            {
                if (element is ParentControl parent)
                {
                    tagList.Add(parent);
                }
            }

            foreach (ParentControl parent in tagList)
            {
                if (parent.customControl is LegTwinMtr || (parent.customControl is Conv && parent.TagName.Contains("Lg")))
                {
                    destComTag = $"{prefix}{parent.TagName}DestCom";
                    destTag = $"{prefix}{parent.TagName}Dest";
                    string commodityInterlock = GetCommodityInterlock(parent, "", parent.FlowsTo);
                    Logic.Text += $"// {parent.customControl.Comment} Destination Commodity\n";
                    Logic.Text += $"{commodityInterlock}\n\n";
                }
            }
        }

        /// <summary>
        /// Entry point: resolves the full FlowsTo list for a leg or Lg-conveyor
        /// (destComTag/destTag must already be set by the caller). Splits the list into
        /// gate children vs. everything else and hands off to the same resolver family
        /// used throughout this file, mirroring the architecture in Paths.xaml.cs - a
        /// deterministic, bottom-up resolution instead of scanning pathString for
        /// OpenControl/CloseControl/DstControl markers left by an earlier pass. Unlike
        /// Paths.xaml.cs, a Leg or Conv reached along the way is never a terminal here:
        /// commodity is a property of the whole physical route, so tracing always
        /// continues through every intermediate conveyor and leg until it reaches the
        /// Tank the material actually ends up in.
        /// </summary>
        public string GetCommodityInterlock(ParentControl parent, string pathString, List<int> flowList, int indentLevel = 0)
        {
            List<ParentControl> gates = new List<ParentControl>();
            List<ParentControl> others = new List<ParentControl>();
            foreach (int id in flowList)
            {
                ParentControl flowsTo = mainLayout.GetControlById(id);
                if (flowsTo.customControl is GateOC || flowsTo.customControl is GateOC4Lmt) { gates.Add(flowsTo); }
                else { others.Add(flowsTo); }
            }

            if (gates.Count > 0)
            {
                return ResolveGatedList(gates, others, "");
            }

            string result = "";
            foreach (ParentControl dest in others)
            {
                result += ResolveDestination(dest, "");
            }
            return result;
        }

        /// <summary>
        /// A conveyor or leg reached as a destination: both are transparent pass-throughs
        /// for commodity tracking (see class-level note on GetCommodityInterlock) - split
        /// its own FlowsTo into gates vs. everything else and keep resolving, the same way
        /// the entry point does for the leg's own top-level FlowsTo.
        /// </summary>
        private string ResolveConveyorOrLeg(ParentControl node, string indent)
        {
            List<ParentControl> gates = new List<ParentControl>();
            List<ParentControl> others = new List<ParentControl>();
            foreach (int id in node.FlowsTo)
            {
                ParentControl child = mainLayout.GetControlById(id);
                if (child.customControl is GateOC || child.customControl is GateOC4Lmt) { gates.Add(child); }
                else { others.Add(child); }
            }
            if (gates.Count == 0)
            {
                if (others.Count == 1)
                {
                    return ResolveDestination(others[0], indent);
                }
                if (others.Count == 0)
                {
                    // Dead end with nothing further modeled - nothing to resolve here.
                    return "";
                }
                // Multiple non-gate children hasn't come up in any layout seen so far;
                // resolve each in sequence rather than guessing at a structure.
                string seq = "";
                foreach (ParentControl o in others) { seq += ResolveDestination(o, indent); }
                return seq;
            }
            return ResolveGatedList(gates, others, indent);
        }

        /// <summary>
        /// Core sibling-gate logic - identical reasoning to ResolveGatedList in
        /// Paths.xaml.cs: a gate with one modeled destination is a chute (mutually
        /// exclusive with sibling chutes, closed falls through to what's next); a gate
        /// with two is a self-contained Y-valve. The "closed"/ambiguous fallback clears
        /// the destination commodity instead of setting a boolean False.
        /// </summary>
        private string ResolveGatedList(List<ParentControl> gates, List<ParentControl> others, string indent)
        {
            List<ParentControl> chutes = gates.Where(g => g.FlowsTo.Count <= 1).ToList();
            List<ParentControl> yValves = gates.Where(g => g.FlowsTo.Count >= 2).ToList();

            if (chutes.Count == 0)
            {
                if (yValves.Count == 1)
                {
                    return ResolveGatePosition(yValves[0], indent);
                }
                if (yValves.Count == 0)
                {
                    if (others.Count > 0)
                    {
                        return ResolveDestination(others[0], indent);
                    }
                    return ClearDestination(indent);
                }
                // Multiple Y-valves with no chutes alongside them hasn't come up in any
                // layout seen so far - falls through to the general chute-style handling
                // below rather than guessing.
            }

            List<ParentControl> exclusionGroup = chutes.Count > 0 ? chutes : gates;
            string s = "";
            for (int i = 0; i < exclusionGroup.Count; i++)
            {
                s += (i == 0 ? "IF " : $"{indent}ELSIF ") + $"{prefix}{exclusionGroup[i].TagName}.OpnPlt";
                foreach (ParentControl other in exclusionGroup)
                {
                    if (!ReferenceEquals(other, exclusionGroup[i])) { s += $" AND {prefix}{other.TagName}.ClsPlt"; }
                }
                s += " THEN\n";
                string body = exclusionGroup[i].FlowsTo.Count > 0
                    ? ResolveDestination(mainLayout.GetControlById(exclusionGroup[i].FlowsTo[0]), indent + "\t")
                    : ClearDestination(indent + "\t");
                s += $"{indent}\t{body}\n";
            }
            s += $"{indent}ELSIF ";
            for (int i = 0; i < exclusionGroup.Count; i++)
            {
                s += (i == 0 ? "" : " AND ") + $"{prefix}{exclusionGroup[i].TagName}.ClsPlt";
            }
            s += " THEN\n";
            if (yValves.Count == 1 && chutes.Count > 0)
            {
                s += $"{indent}\t{ResolveGatePosition(yValves[0], indent + "\t")}\n";
            }
            else if (others.Count > 0)
            {
                s += $"{indent}\t{ResolveDestination(others[0], indent + "\t")}\n";
            }
            else
            {
                s += $"{indent}\t{ClearDestination(indent + "\t")}\n";
            }
            // Gate states that are neither cleanly "one open, rest closed" nor "all
            // closed" (a switch mid-travel, or both asserted at once on a fault) always
            // clear the destination rather than leaving it unassigned.
            s += $"{indent}ELSE\n{indent}\t{ClearDestination(indent + "\t")}\n{indent}END_IF";
            return s;
        }

        /// <summary>
        /// A gate reached directly as a destination (a distributor position that is
        /// itself a gate, or a lone Y-valve under ResolveGatedList): open -> first
        /// destination, closed -> second destination (clears the destination when there
        /// is no second).
        /// </summary>
        private string ResolveGatePosition(ParentControl gate, string indent)
        {
            string open = gate.FlowsTo.Count > 0
                ? ResolveDestination(mainLayout.GetControlById(gate.FlowsTo[0]), indent + "\t")
                : ClearDestination(indent + "\t");
            string closed = gate.FlowsTo.Count > 1
                ? ResolveDestination(mainLayout.GetControlById(gate.FlowsTo[1]), indent + "\t")
                : ClearDestination(indent + "\t");
            string s = $"IF {prefix}{gate.TagName}.OpnPlt THEN\n";
            s += $"{indent}\t{open}\n";
            s += $"{indent}ELSIF {prefix}{gate.TagName}.ClsPlt THEN\n";
            s += $"{indent}\t{closed}\n";
            s += $"{indent}ELSE\n{indent}\t{ClearDestination(indent + "\t")}\n{indent}END_IF";
            return s;
        }

        /// <summary>
        /// Fully-resolved logic for one distributor: one branch per position, each
        /// position resolved via ResolveDestination like any other destination.
        /// </summary>
        private string ResolveDistributor(ParentControl dst, string indent)
        {
            string s = "";
            for (int i = 0; i < dst.FlowsTo.Count; i++)
            {
                ParentControl d = mainLayout.GetControlById(dst.FlowsTo[i]);
                s += (i == 0 ? "IF " : $"{indent}ELSIF ") + $"{prefix}{dst.TagName}.Pos='{d.customControl.Comment}' THEN\n";
                s += $"{indent}\t{ResolveDestination(d, indent + "\t")}\n";
            }
            s += $"{indent}ELSE\n{indent}\t{ClearDestination(indent + "\t")}\n{indent}END_IF";
            return s;
        }

        /// <summary>
        /// What reaching a destination means: tank -> set the destination commodity and
        /// descriptive text (terminal - this is the whole point of the trace), gate ->
        /// expand via ResolveGatePosition, distributor -> expand via ResolveDistributor,
        /// conveyor or leg -> transparent pass-through via ResolveConveyorOrLeg.
        /// </summary>
        private string ResolveDestination(ParentControl dest, string indent)
        {
            if (dest.customControl is Tank)
            {
                return $"{destComTag} := {prefix}{dest.TagName}.Com; // {dest.customControl.Comment} Destination\n{indent}{destTag} := '{dest.customControl.Comment}';";
            }
            if (dest.customControl is SchlagelDst || dest.customControl is DstLimits)
            {
                return ResolveDistributor(dest, indent);
            }
            if (dest.customControl is GateOC || dest.customControl is GateOC4Lmt)
            {
                return ResolveGatePosition(dest, indent);
            }
            if (dest.customControl is Conv || dest.customControl is LegTwinMtr)
            {
                return ResolveConveyorOrLeg(dest, indent);
            }
            return ClearDestination(indent);
        }

        /// <summary>
        /// The "no valid destination" leaf used throughout: clears both the commodity
        /// and descriptive text, matching the original file's convention.
        /// </summary>
        private string ClearDestination(string indent)
        {
            return $"{destComTag} := '';\n{indent}{destTag} := '';";
        }

        public static string GetIndex(string input)
        {
            string[] targets = { "OpenControl", "CloseControl", "DstControl" };

            int firstOccurrenceIndex = int.MaxValue;
            string firstString = null;

            // Find the first occurrence of any of the target strings
            foreach (var target in targets)
            {
                int index = input.IndexOf(target);
                if (index != -1 && index < firstOccurrenceIndex)
                {
                    firstOccurrenceIndex = index;
                    firstString = target;
                }
            }

            if (firstOccurrenceIndex == int.MaxValue)
            {
                //None of the target strings were found in the input.
                return "";
                
            }

            // Find the preceding newline character's position relative to the first occurrence string.
            int newLineIndex = input.LastIndexOf('\n', firstOccurrenceIndex);

            if (newLineIndex == -1)
            {
                // No preceding newline was found before the target string
                return "";
            }

            // Calculate the substring between the newline and the first occurrence string.
            string between = input.Substring(newLineIndex + 1, firstOccurrenceIndex - newLineIndex - 1);

            // Count the tabs in that substring.
            int indentLevel = between.Count(c => c == '\t');

            string indent = new String('\t', indentLevel);
            return indent;
        }
    }
}
