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
    public sealed partial class Gates : Page
    {
        private Main_Layout mainLayout;
        private List<ParentControl> tagList = new List<ParentControl>();
        string prefix;
        ParentControl gateParent;
        public Gates()
        {
            this.InitializeComponent();
            mainLayout = Main_Layout.CurrentInstance;
        }

        public void Refresh()
        {
            Canvas canvas = mainLayout.canvas;
            tagList.Clear();
            Tags.Text = "PROGRAM Gates\nVAR\n";
            Logic.Text = "";
            prefix = mainLayout.prefix;

            foreach (var element in canvas.Children)
            {
                if (element is ParentControl parent)
                {
                    if (parent.customControl is GatePct || parent.customControl is GateVFD || parent.customControl is GateOC || parent.customControl is GateOC4Lmt)
                    {
                        tagList.Add(parent);
                    }
                }
            }

            tagList.Sort(new ParentControlComparer());

            foreach (ParentControl parent in tagList)
            {
                string tagName = parent.TagName;

                if (parent.customControl is GatePct gatePct)
                {
                    Tags.Text += $"\t{tagName}: Gate_Pct;\n";
                    Logic.Text += $"\n\n// {gatePct.Comment}\n";
                    Logic.Text += $"{tagName}(GtPctIn:=GVL.{prefix}{tagName});\n";
                    if (parent.FlowsTo.Count == 1)
                    {
                        gateParent = parent;
                        string name = parent.TagName;
                        Logic.Text += GetGateInterlock(parent, "", parent.FlowsTo);
                    }
                }
                else if (parent.customControl is GateOC gateOc)
                {
                    Tags.Text += $"\t{tagName}: Gate_OC;\n";
                    Logic.Text += $"\n\n// {gateOc.Comment}\n";
                    Logic.Text += $"{tagName}(GtIn:=GVL.{prefix}{tagName});\n";
                }
                else if (parent.customControl is GateOC4Lmt gateOc4Lmt)
                {
                    Tags.Text += $"\t{tagName}: Gate_OC_4Lmt;\n";
                    Logic.Text += $"\n\n// {gateOc4Lmt.Comment}\n";
                    Logic.Text += $"{tagName}(GtIn:=GVL.{prefix}{tagName});\n";
                }
                else if (parent.customControl is GateVFD gateVfd)
                {
                    Tags.Text += $"\t{tagName}: Gate_VFD;\n";
                    Logic.Text += $"\n\n// {gateVfd.Comment}\n";
                    Logic.Text += $"{tagName}(GtIn:=GVL.{prefix}{tagName});\n";
                    if (parent.FlowsTo.Count == 1)
                    {
                        gateParent = parent;
                        Logic.Text += GetGateInterlock(parent, "", parent.FlowsTo);
                    }
                }
            }
            Tags.Text += "END_VAR";
        }

        string gateParentComTag;

        /// <summary>
        /// Resolves the interlock for one modulating gate (GatePct/GateVFD with exactly
        /// one modeled path) - the same deterministic, bottom-up architecture as
        /// Paths.xaml.cs and Destination_Commodity.xaml.cs: no OpenControl/CloseControl/
        /// ConvControl markers scanned for after the fact, just direct recursive
        /// resolution. `gateParent` (set by the caller in Refresh) is the modulating gate
        /// whose Inlk this whole call computes; it stays constant across the recursion
        /// while the resolved node walks forward through the chain.
        ///
        /// Unlike Paths.xaml.cs, every intermediate conveyor along the way must have its
        /// own Load bit on before the chain is trusted further - this file is checking
        /// whether a specific, currently-loaded physical path exists all the way to a
        /// leg whose queued commodity matches this gate's own. A Leg (or Conv containing
        /// "Lg") is the terminal case: Inlk is only ever true if that leg's own Inlk is
        /// on AND the commodity currently queued at this gate matches the leg's
        /// destination commodity.
        /// </summary>
        public string GetGateInterlock(ParentControl parent, string pathString, List<int> flowList, int indentLevel = 0)
        {
            gateParentComTag = gateParent.TagName.Contains("BtGt")
                ? gateParent.TagName.Replace("BtGt", ".Com")
                : gateParent.TagName.Replace("Gt", "") + "Com";

            string result = "";
            foreach (int id in flowList)
            {
                result += ResolveDestination(mainLayout.GetControlById(id), "");
            }
            return result;
        }

        /// <summary>
        /// A plain conveyor along the chain: its own gate children (if any) get the same
        /// chute/Y-valve treatment as ResolveGatedList; with no gates, the chain simply
        /// continues to whatever's next. Either way, this conveyor's own Load must be on
        /// first - matches the original design intent (every segment must actually have
        /// material moving on it for the interlock to hold).
        /// </summary>
        private string ResolveConveyor(ParentControl conv, string indent)
        {
            List<ParentControl> gates = new List<ParentControl>();
            List<ParentControl> others = new List<ParentControl>();
            foreach (int id in conv.FlowsTo)
            {
                ParentControl child = mainLayout.GetControlById(id);
                if (child.customControl is GateOC || child.customControl is GateOC4Lmt) { gates.Add(child); }
                else { others.Add(child); }
            }

            string inner;
            if (gates.Count > 0)
            {
                inner = ResolveGatedList(gates, others, indent + "\t");
            }
            else if (others.Count == 1)
            {
                inner = ResolveDestination(others[0], indent + "\t");
            }
            else if (others.Count == 0)
            {
                inner = ClearInterlock();
            }
            else
            {
                // Multiple non-gate children hasn't come up in any layout seen so far;
                // resolve each in sequence rather than guessing at a structure.
                string seq = "";
                foreach (ParentControl o in others) { seq += ResolveDestination(o, indent + "\t"); }
                inner = seq;
            }
            return $"IF {prefix}{conv.TagName}.Load THEN\n{indent}\t{inner}\n{indent}ELSE\n{indent}\t{ClearInterlock()}\n{indent}END_IF";
        }

        /// <summary>
        /// Core sibling-gate logic - same reasoning as ResolveGatedList in
        /// Paths.xaml.cs: a gate with one modeled destination is a chute (mutually
        /// exclusive with sibling chutes, closed falls through to what's next); a gate
        /// with two is a self-contained Y-valve.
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
                    return ClearInterlock();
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
                    : ClearInterlock();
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
                s += $"{indent}\t{ClearInterlock()}\n";
            }
            // Gate states that are neither cleanly "one open, rest closed" nor "all
            // closed" (a switch mid-travel, or both asserted at once on a fault) always
            // clear the interlock rather than leaving it unassigned.
            s += $"{indent}ELSE\n{indent}\t{ClearInterlock()}\n{indent}END_IF";
            return s;
        }

        /// <summary>
        /// A gate reached directly as a destination (no intervening conveyor): open ->
        /// first destination, closed -> second destination (clears the interlock when
        /// there is no second).
        /// </summary>
        private string ResolveGatePosition(ParentControl gate, string indent)
        {
            string open = gate.FlowsTo.Count > 0
                ? ResolveDestination(mainLayout.GetControlById(gate.FlowsTo[0]), indent + "\t")
                : ClearInterlock();
            string closed = gate.FlowsTo.Count > 1
                ? ResolveDestination(mainLayout.GetControlById(gate.FlowsTo[1]), indent + "\t")
                : ClearInterlock();
            string s = $"IF {prefix}{gate.TagName}.OpnPlt THEN\n";
            s += $"{indent}\t{open}\n";
            s += $"{indent}ELSIF {prefix}{gate.TagName}.ClsPlt THEN\n";
            s += $"{indent}\t{closed}\n";
            s += $"{indent}ELSE\n{indent}\t{ClearInterlock()}\n{indent}END_IF";
            return s;
        }

        /// <summary>
        /// One branch per distributor position, each resolved via ResolveDestination
        /// like any other destination. Included for completeness/consistency with the
        /// rest of this file family, even though no modulating gate's chain reaches a
        /// distributor before hitting a terminal leg in any layout seen so far.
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
            s += $"{indent}ELSE\n{indent}\t{ClearInterlock()}\n{indent}END_IF";
            return s;
        }

        /// <summary>
        /// What reaching a destination means: a Leg (or Conv containing "Lg") is
        /// terminal - Inlk is only true if that leg's own Inlk is on AND the commodity
        /// currently queued at this modulating gate matches the leg's destination
        /// commodity. Conveyor -> ResolveConveyor. Gate or distributor reached directly
        /// (no intervening conveyor) -> expand the same way Paths.xaml.cs does.
        /// A Tank reached directly, or a second modulating gate (GatePct/GateVFD)
        /// nested in the chain, has no "DestCom" concept to compare against in this
        /// file's model - clears the interlock rather than guessing at one.
        /// </summary>
        private string ResolveDestination(ParentControl dest, string indent)
        {
            if (dest.customControl is LegTwinMtr || (dest.customControl is Conv && dest.TagName.Contains("Lg")))
            {
                return $"IF {prefix}{dest.TagName}.Inlk THEN\n{indent}\tIF (GVL.{gateParentComTag} = GVL.{dest.TagName}DestCom) THEN\n"
                     + $"{indent}\t\t{ClearInterlock(true)}\n{indent}\tELSE\n{indent}\t\t{ClearInterlock()}\n{indent}\tEND_IF\n"
                     + $"{indent}ELSE\n{indent}\t{ClearInterlock()}\n{indent}END_IF";
            }
            if (dest.customControl is Conv)
            {
                return ResolveConveyor(dest, indent);
            }
            if (dest.customControl is GateOC || dest.customControl is GateOC4Lmt)
            {
                return ResolveGatePosition(dest, indent);
            }
            if (dest.customControl is SchlagelDst || dest.customControl is DstLimits)
            {
                return ResolveDistributor(dest, indent);
            }
            return ClearInterlock();
        }

        /// <summary>
        /// The gate-parent's Inlk assignment used throughout: FALSE everywhere except
        /// the one spot where the commodity actually matches, which passes value=true.
        /// </summary>
        private string ClearInterlock(bool value = false)
        {
            return $"{prefix}{gateParent.TagName}.Inlk := {(value ? "TRUE" : "FALSE")};";
        }

    }

}
