using Codesys_Automation.User_Controls;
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

// The Blank Page item template is documented at https://go.microsoft.com/fwlink/?LinkId=234238

namespace Codesys_Automation.Views
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class Paths : Page
    {
        private Main_Layout mainLayout;
        private List<ParentControl> tagList = new List<ParentControl>();
        string prefix;
        string pathTag;
        public Paths()
        {
            this.InitializeComponent();
            mainLayout = Main_Layout.CurrentInstance;
        }
        public void Refresh()
        {
            Canvas canvas = mainLayout.canvas;
            tagList.Clear();
            Logic.Text = "";
            prefix = "GVL." + mainLayout.prefix;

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
                    pathTag = $"{prefix}{parent.TagName}.Inlk";
                    string path = GetPaths(parent, "", parent.FlowsTo, prefix);
                    Logic.Text += $"\n\n// {parent.customControl.Comment} Interlock\n";
                    Logic.Text += $"{path}\n";
                }
            }
            foreach (ParentControl parent in tagList)
            {
                if (parent.customControl is Conv && !parent.TagName.Contains("Lg"))
                {
                    pathTag = $"{prefix}{parent.TagName}.Path";
                    string path = GetPaths(parent, "", parent.FlowsTo, prefix);
                    Logic.Text += $"\n\n// {parent.customControl.Comment} Path\n";
                    Logic.Text += $"{path}\n";
                }
            }
        }

        /// <summary>
        /// Entry point: resolves the full FlowsTo list for a leg or standalone conveyor
        /// (pathTag must already be set by the caller). Splits the list into gate
        /// children vs. everything else and hands off to the same ResolveGatedList /
        /// ResolveDestination logic used everywhere else in this file, so a leg or
        /// conveyor's own gates behave identically to a conveyor reached indirectly
        /// (e.g. as a distributor position or another gate's destination).
        /// </summary>
        public string GetPaths(ParentControl parent, string pathString, List<int> flowList, string prefix, int indentLevel = 0)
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
                return ResolveGatedList(gates, others, "", prefix, parent);
            }

            // No gates at this level: resolve each destination in turn. In every real
            // layout seen so far there is exactly one; if more than one non-gate item
            // is ever modeled here, each gets its own resolved statement in sequence.
            string result = "";
            foreach (ParentControl dest in others)
            {
                result += ResolveDestination(dest, "", prefix);
            }
            return result;
        }
        /// <summary>
        /// Fully-resolved logic for one distributor: one branch per position,
        /// each position resolved via ResolveDestination like any other destination.
        /// </summary>
        private string ResolveDistributor(ParentControl dst, string indent, string prefix)
        {
            string s = "";
            for (int i = 0; i < dst.FlowsTo.Count; i++)
            {
                ParentControl d = mainLayout.GetControlById(dst.FlowsTo[i]);
                s += (i == 0 ? "IF " : $"{indent}ELSIF ") + $"{prefix}{dst.TagName}.Pos='{d.customControl.Comment}' THEN\n";
                s += $"{indent}\t{ResolveDestination(d, indent + "\t", prefix)}\n";
            }
            s += $"{indent}ELSE\n{indent}\t{pathTag} := False;\n{indent}END_IF";
            return s;
        }

        /// <summary>
        /// Splits a conveyor's own FlowsTo into gate children vs. everything else, then
        /// hands off to ResolveGatedList with this conveyor as the owner. No gate
        /// children -> the conveyor's own Load, with nothing further to resolve.
        /// </summary>
        private string ResolveConveyor(ParentControl conv, string indent, string prefix)
        {
            List<ParentControl> gates = new List<ParentControl>();
            List<ParentControl> others = new List<ParentControl>();
            foreach (int id in conv.FlowsTo)
            {
                ParentControl child = mainLayout.GetControlById(id);
                if (child.customControl is GateOC || child.customControl is GateOC4Lmt) { gates.Add(child); }
                else { others.Add(child); }
            }
            if (gates.Count == 0)
            {
                return $"{pathTag} := {prefix}{conv.TagName}.Load;";
            }
            return ResolveGatedList(gates, others, indent, prefix, conv);
        }

        /// <summary>
        /// Core sibling-gate logic shared everywhere a set of gate children is resolved
        /// (a conveyor's own gates in ResolveConveyor, or a leg/standalone conveyor's
        /// top-level FlowsTo in GetPaths). Two kinds of gate, per how the physical plant
        /// actually works:
        ///   - Chute (1 own destination): closed means material simply continues past
        ///     it to whatever's next. Multiple chutes on one conveyor are mutually
        ///     exclusive - exactly one open, all others closed.
        ///   - Y-valve (2 own destinations): a self-contained diverter that floats
        ///     between its own two destinations based on its own open/closed state -
        ///     it does not compete with sibling chutes for "which one is open."
        /// A chute chain that closes out falls through to a single Y-valve if there is
        /// one, otherwise to a non-gate sibling (e.g. a tank drop, or a distributor
        /// continuing the route), otherwise False.
        /// `owner` is the conveyor (or top-level leg/conveyor) whose FlowsTo this list
        /// came from - passed through so that a gate dropping straight into a Tank uses
        /// the owner's own Load bit (material must actually be on this conveyor for the
        /// tank drop to be valid) rather than an unconditional True.
        /// </summary>
        private string ResolveGatedList(List<ParentControl> gates, List<ParentControl> others, string indent, string prefix, ParentControl owner)
        {
            List<ParentControl> chutes = gates.Where(g => g.FlowsTo.Count <= 1).ToList();
            List<ParentControl> yValves = gates.Where(g => g.FlowsTo.Count >= 2).ToList();

            if (chutes.Count == 0)
            {
                // No mutual-exclusion chain needed: a lone Y-valve is fully self-contained.
                if (yValves.Count == 1)
                {
                    return ResolveGatePosition(yValves[0], indent, prefix, owner);
                }
                if (yValves.Count == 0)
                {
                    if (others.Count > 0)
                    {
                        return ResolveDestination(others[0], indent, prefix, owner);
                    }
                    return $"{pathTag} := False;";
                }
                // Multiple Y-valves with no chutes alongside them hasn't come up in any
                // layout seen so far - falls through to the general chute-style handling
                // below (each Y-valve's first destination only) rather than guessing.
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
                    ? ResolveDestination(mainLayout.GetControlById(exclusionGroup[i].FlowsTo[0]), indent + "\t", prefix, owner)
                    : $"{pathTag} := False;";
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
                s += $"{indent}\t{ResolveGatePosition(yValves[0], indent + "\t", prefix, owner)}\n";
            }
            else if (others.Count > 0)
            {
                s += $"{indent}\t{ResolveDestination(others[0], indent + "\t", prefix, owner)}\n";
            }
            else
            {
                s += $"{indent}\t{pathTag} := False;\n";
            }
            // Covers the remaining case: gate states that are neither cleanly "one open,
            // rest closed" nor "all closed" (a switch mid-travel, or both switches
            // asserted at once on a real fault) - always fall back to False rather than
            // leaving the tag unassigned.
            s += $"{indent}ELSE\n{indent}\t{pathTag} := False;\n{indent}END_IF";
            return s;
        }

        /// <summary>
        /// A gate reached directly as a destination in its own right (e.g. a distributor
        /// position that is itself a gate, not a conveyor's child gate): open -> first
        /// destination, closed -> second destination (False when there is no second).
        /// `owner` carries through the same Tank/Load substitution as ResolveGatedList;
        /// pass null when there is no enclosing conveyor (e.g. a gate reached directly as
        /// a distributor position).
        /// </summary>
        private string ResolveGatePosition(ParentControl gate, string indent, string prefix, ParentControl owner = null)
        {
            string open = gate.FlowsTo.Count > 0
                ? ResolveDestination(mainLayout.GetControlById(gate.FlowsTo[0]), indent + "\t", prefix, owner)
                : $"{pathTag} := False;";
            string closed = gate.FlowsTo.Count > 1
                ? ResolveDestination(mainLayout.GetControlById(gate.FlowsTo[1]), indent + "\t", prefix, owner)
                : $"{pathTag} := False;";
            string s = $"IF {prefix}{gate.TagName}.OpnPlt THEN\n";
            s += $"{indent}\t{open}\n";
            s += $"{indent}ELSIF {prefix}{gate.TagName}.ClsPlt THEN\n";
            s += $"{indent}\t{closed}\n";
            s += $"{indent}ELSE\n{indent}\t{pathTag} := False;\n{indent}END_IF";
            return s;
        }

        /// <summary>
        /// What reaching a destination means for the path tag: tank -> True (or the
        /// owner conveyor's own Load, if this tank was reached through one of that
        /// conveyor's gates - material must actually be on the conveyor for the tank
        /// drop to be valid), leg -> Load AND Inlk, conveyor -> ResolveConveyor (Load, or
        /// gate branching if it has gate children of its own), nested distributor or gate
        /// -> expand. This is called uniformly everywhere a destination is reached, so a
        /// conveyor's own gates are honored the same way whether it's a direct
        /// distributor position or reached indirectly through another gate.
        /// `owner` is optional and only affects the Tank case; omit it (or pass null)
        /// when there is no enclosing conveyor, e.g. a distributor position with no
        /// intervening conveyor at all.
        /// </summary>
        private string ResolveDestination(ParentControl dest, string indent, string prefix, ParentControl owner = null)
        {
            if (dest.customControl is Tank)
            {
                if (owner != null && (owner.customControl is Conv || owner.customControl is LegTwinMtr))
                {
                    return $"{pathTag} := {prefix}{owner.TagName}.Load;";
                }
                return $"{pathTag} := True;";
            }
            if (dest.customControl is LegTwinMtr || (dest.customControl is Conv && dest.TagName.Contains("Lg")))
            {
                return $"{pathTag} := {prefix}{dest.TagName}.Load AND {prefix}{dest.TagName}.Inlk;";
            }
            if (dest.customControl is SchlagelDst || dest.customControl is DstLimits)
            {
                return ResolveDistributor(dest, indent, prefix);
            }
            if (dest.customControl is GateOC || dest.customControl is GateOC4Lmt)
            {
                return ResolveGatePosition(dest, indent, prefix, owner);
            }
            if (dest.customControl is Conv)
            {
                return ResolveConveyor(dest, indent, prefix);
            }
            return $"{pathTag} := False;";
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
        public static string ReplaceLastEndIf(string source, string replace)
        {
            if (source.EndsWith("END_IF\r"))
            {
                return source.Substring(0, source.Length - "END_IF\r".Length) + replace;
            }
            else
            {
                source += "\n\n";
            }
            return source;
        }
    }
}
