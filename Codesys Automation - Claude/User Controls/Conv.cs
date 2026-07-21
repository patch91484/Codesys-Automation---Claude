using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Codesys_Automation.User_Controls
{
    public class Conv : ICustomControl
    {
        public string TagName { get; set; }
        public string Comment { get; set; }
        public string Amm { get; set; }
        public string Auto { get; set; }
        public string BrAux { get; set; }
        public string BrTrp { get; set; }
        public string LocStrtPb { get; set; }
        public string LocStpPb { get; set; }
        public string MtrL { get; set; }
        public string OLdTrp { get; set; }
        public string OLdRst { get; set; }
        public string PlgL { get; set; }
        public string Rn { get; set; }
        public string Run { get; set; }
        public string SlkChnL { get; set; }
        public string Slo10 { get; set; }
        public string Slo20 { get; set; }
        public string Spd { get; set; }
        public string VoltsOk { get; set; }

        public string ConvType { get; set; }

        private static List<string> ConvTypes = new List<string> { "Wired", "PSTX Conv", "C445 Conv", "DG1 Conv"};

        public static List<string> GetConvType()
        {
            return ConvTypes;
        }

        public void SetType(string type)
        {
            ConvType = type;
        }

        public IEnumerator<string> GetEnumerator()
        {
            yield return Amm;
            yield return Auto;
            yield return BrAux;
            yield return BrTrp;
            yield return MtrL;
            yield return OLdTrp;
            yield return OLdRst;
            yield return PlgL;
            yield return Rn;
            yield return Run;
            yield return SlkChnL;
            yield return Slo10;
            yield return Slo20;
            yield return Spd;
        }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }


}
