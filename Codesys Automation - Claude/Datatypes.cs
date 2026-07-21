using Codesys_Automation.User_Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Shapes;

namespace Codesys_Automation
{
    public class Acc
    {
        public int Rt { get; set; }
        public int Ns { get; set; }
        public int MtnRt { get; set; }
        public int MtnRtSet { get; set; }
        public bool MtnWrn { get; set; }
        public bool MtnRst { get; set; }

    }

    public class HazmonCMC
    {
        public bool EsBrgAlrm { get; set; }
        public int EsBrgAlrmSet { get; set; }
        public int EsBrgInput { get; set; }
        public bool EsBrgRoRAlrm { get; set; }
        public bool EsBrgWrn { get; set; }
        public int EsBrgWrnSet { get; set; }
        public bool WsBrgAlrm { get; set; }
        public int WsBrgAlrmSet { get; set; }
        public int WsBrgInput { get; set; }
        public bool WsBrgRoRAlrm { get; set; }
        public bool WsBrgWrn { get; set; }
        public int WsBrgWrnSet { get; set; }
        public bool BrgDiffAlrm { get; set; }
        public int BrgDiffSet { get; set; }
        public bool EsAlignAlrm { get; set; }
        public int EsAlignAlrmSet { get; set; }
        public int EsAlignInput { get; set; }
        public bool EsAlignRoRAlrm { get; set; }
        public bool EsAlignWrn { get; set; }
        public int EsAlignWrnSet { get; set; }
        public bool WsAlignAlrm { get; set; }
        public int WsAlignAlrmSet { get; set; }
        public int WsAlignInput { get; set; }
        public bool WsAlignRoRAlrm { get; set; }
        public bool WsAlignWrn { get; set; }
        public int WsAlignWrnSet { get; set; }
        public bool AlignDiffAlrm { get; set; }
        public int AlignDiffSet { get; set; }
        public bool NoBrgAlrm { get; set; }
        public int NoBrgAlrmSet { get; set; }
        public int NoBrgInput { get; set; }
        public bool NoBrgRoRAlrm { get; set; }
        public bool NoBrgWrn { get; set; }
        public int NoBrgWrnSet { get; set; }
        public bool SoBrgAlrm { get; set; }
        public int SoBrgAlrmSet { get; set; }
        public int SoBrgInput { get; set; }
        public bool SoBrgRoRAlrm { get; set; }
        public bool SoBrgWrn { get; set; }
        public int SoBrgWrnSet { get; set; }
        public bool NoAlignAlrm { get; set; }
        public int NoAlignAlrmSet { get; set; }
        public int NoAlignInput { get; set; }
        public bool NoAlignRoRAlrm { get; set; }
        public bool NoAlignWrn { get; set; }
        public int NoAlignWrnSet { get; set; }
        public bool SoAlignAlrm { get; set; }
        public int SoAlignAlrmSet { get; set; }
        public int SoAlignInput { get; set; }
        public bool SoAlignRoRAlrm { get; set; }
        public bool SoAlignWrn { get; set; }
        public int SoAlignWrnSet { get; set; }
    }


    public class EqOptions
    {
        public bool EnblAuto { get; set; }
        public bool EnblPlgL { get; set; }
        public bool EnblSlkChnL { get; set; }
        public bool EnblBrAux { get; set; }
        public bool EnblBrTrp { get; set; }
        public bool EnblMtrL { get; set; }
        public bool EnblOLdTrp { get; set; }
        public bool EnblSlo10 { get; set; }
        public bool EnblSlo20 { get; set; }
        public bool EnblStatus { get; set; }
        public bool EnblPctSpd { get; set; }
        public bool EnblHazmonAlrm { get; set; }
        public bool EnblNoSoBrg { get; set; }
        public bool EnblEsWsBrg { get; set; }
        public bool EnblNoSoAlign { get; set; }
        public bool EnblEsWsAlign { get; set; }
    }

    public class @float
    {
        public string Node { get; set; }
        public float Address { get; set; }
    }

    public class PropertyNameValue<T> : INotifyPropertyChanged
    {
        public string Name { get; set; }

        private T _value;
        public T Value
        {
            get { return _value; }
            set
            {
                if (!EqualityComparer<T>.Default.Equals(_value, value))
                {
                    _value = value;
                    OnPropertyChanged();
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }


    public class StringFormatConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, string language)
        {
            if (value == null || parameter == null)
                return value;

            string format = (string)parameter;
            if (value is float floatValue)
            {
                return string.Format(format, floatValue);
            }
            return value;
        }

        public object ConvertBack(object value, Type targetType, object parameter, string language)
        {
            throw new NotImplementedException();
        }
    }
    public class SerializableParentControl
    {
        public List<int> FlowsTo { get; set; }
        public int Id { get; set; }
        public string ParentType { get; set; }
        public List<Tuple<string,object>> Addresses { get; set; }
        public string TagName { get; set; }
        public string Comment { get; set; }
        public double CanvasLeft { get; set; }
        public double CanvasTop { get; set; }
    }

    /// <summary>
    /// Global, per-project auto-addressing state from the Main Layout canvas - the GVL
    /// tag prefix, the I/O card prefix, the next-available I/O counters, and how many
    /// points fit per card. Previously these only ever lived in the page's text boxes
    /// and were lost every time the program closed.
    /// </summary>
    public class ProjectSettings
    {
        public string TagPrefix { get; set; }
        public string IoPrefix { get; set; }
        public float NextInput { get; set; }
        public float NextOutput { get; set; }
        public float NextAnalog { get; set; }
        public int InputsPerCard { get; set; }
        public int OutputsPerCard { get; set; }
        public int AnalogsPerCard { get; set; }
    }

    /// <summary>
    /// The save-file shape: project settings plus every control on the canvas. Legacy
    /// files saved before ProjectSettings existed are a bare JSON array of controls with
    /// no wrapping object at all - MainPage.OpenState() detects that shape and falls back
    /// to the defaults Main_Layout already starts up with, rather than deserializing into
    /// this class.
    /// </summary>
    public class ProjectState
    {
        public ProjectSettings Settings { get; set; }
        public List<SerializableParentControl> Controls { get; set; }
    }

    public class CustomComparer : IComparer<Tuple<string,string>>
    {
        // Sort the list by address node numbers then starting with I then O then AI.
        // If it is another type, sort to the bottom
        public int Compare(Tuple<string,string> x, Tuple<string,string> y)
        {
            string[] xSplit = x.Item2.Split('_');
            string[] ySplit = y.Item2.Split('_');

            if (xSplit.Length == 2 && ySplit.Length == 2)
            {
                int xPriority = GetPriority(xSplit[0]);
                int yPriority = GetPriority(ySplit[0]);

                if (xPriority != yPriority)
                {
                    return xPriority.CompareTo(yPriority);
                }
                else
                {
                    var xFirstPart = Regex.Match(xSplit[0], @"\d+").Value;
                    var yFirstPart = Regex.Match(ySplit[0], @"\d+").Value;

                    if (xFirstPart != yFirstPart && int.TryParse(xFirstPart, out int xNum) && int.TryParse(yFirstPart, out int yNum))
                    {
                        return xNum.CompareTo(yNum);
                    }
                    else
                    {
                        if (int.TryParse(xSplit[1], out int xSecondPart) && int.TryParse(ySplit[1], out int ySecondPart))
                        {
                            return xSecondPart.CompareTo(ySecondPart);
                        }
                        else
                        {
                            return xSplit[1].CompareTo(ySplit[1]);
                        }
                    }
                }
            }

            else if (xSplit.Length == 2 && ySplit.Length == 3)
            {
                return -1;
            }
            else if(xSplit.Length == 3 && ySplit.Length == 2)
            {
                return 1;
            }
            else if (xSplit.Length == 3 && ySplit.Length == 3)
            {
                if (xSplit[0] != ySplit[0])
                {
                    return xSplit[0].CompareTo(ySplit[0]);
                }
                else
                {
                    int xPriority = GetPriority(xSplit[1]);
                    int yPriority = GetPriority(ySplit[1]);

                    if (xPriority != yPriority)
                    {
                        return xPriority.CompareTo(yPriority);
                    }
                    else
                    {
                        if (xSplit[1] != ySplit[1])
                        {
                            return xSplit[1].CompareTo(ySplit[1]);
                        }
                        else
                        {
                            return xSplit[2].CompareTo(ySplit[2]);
                        }
                    }
                }
            }
            // If the address does not contain "_", then it is of another type (PSTX, C445, ect) sort these to the bottom
            else if (xSplit.Length == 1 && ySplit.Length > 1) { return 1; }
            else if (xSplit.Length > 1 && ySplit.Length == 1) { return -1; }
            // Sort IFS nodes
            else if(x.Item1.EndsWith("Node") && y.Item1.EndsWith("Node"))
            {
                return Int32.Parse(x.Item2).CompareTo(Int32.Parse(y.Item2));
            }
            else if (x.Item1.EndsWith("Node") && !y.Item1.EndsWith("Node")) { return -1; }
            else if (!x.Item1.EndsWith("Node") && y.Item1.EndsWith("Node")) { return 1; }
            // Sort PTSX, C445, etc according to GetPriority
            else if (xSplit.Length == 1 && ySplit.Length == 1 && (xSplit[0] != ySplit[0]))
            {
                int xPriority = GetPriority(xSplit[0]);
                int yPriority = GetPriority(ySplit[0]);

                return xPriority.CompareTo(yPriority);
            }
            // Sort by tag name if types are equal
            else if (xSplit.Length == 1 && ySplit.Length == 1 && (xSplit[0] == ySplit[0]))
            {
                return x.Item1.CompareTo(y.Item1);
            }


                return 0;
        }

        private int GetPriority(string s)
        {
            switch (s)
            {
                case var str when str.StartsWith("I"):
                    return 1;
                case var str when str.StartsWith("O"):
                    return 2;
                case var str when str.StartsWith("AI"):
                    return 3;
                case var str when str == "PSTX LegTwinMtr":
                    return 4;
                case var str when str == "PSTX Conv":
                    return 5;
                case var str when str == "C445 Conv":
                    return 6;
                case var str when str == "DG1 Conv":
                    return 7;
                default:
                    return 8;
            }
        }
    }

    public class ParentControlComparer : IComparer<ParentControl>
    {
        public int Compare(ParentControl x, ParentControl y)
        {
            string xType = x.customControl.ToString().Split('.')[2];
            string yType = y.customControl.ToString().Split('.')[2];

            int xPriority = GetPriority(xType);
            int yPriority = GetPriority(yType);

            if (xType == yType)
            {
                return x.TagName.CompareTo(y.TagName);
            }
            else
            {
                return xPriority.CompareTo(yPriority);
            }

        }

        private int GetPriority(string s)
        {
            switch (s)
            {
                case var str when str == "LegTwinMtr":
                    return 1;
                case var str when str == "Conv":
                    return 2;
                case var str when str == "Tank":
                    return 3;
                case var str when str == "Fan":
                    return 4;
                case var str when str == "GateOC":
                    return 5;
                case var str when str == "GateOC4Lmt":
                    return 6;
                case var str when str == "GatePct":
                    return 7;
                case var str when str == "GateVFD":
                    return 8;
                default:
                    return 9;
            }
        }
    }
}
