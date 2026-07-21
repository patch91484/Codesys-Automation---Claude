using System.Collections.Generic;

namespace Codesys_Automation.User_Controls
{
    public class LegTwinMtr : ICustomControl
    {
        public string TagName { get; set; }
        public string Comment { get; set; }
        public string Amm1 { get; set; }
        public string Amm2 { get; set; }
        public string Auto1 { get; set; }
        public string Auto2 { get; set; }
        public string BrAux1 { get; set; }
        public string BrAux2 { get; set; }
        public string BrTrp1 { get; set; }
        public string BrTrp2 { get; set; }
        public string MtrL { get; set; }
        public string OLdTrp1 { get; set; }
        public string OLdTrp2 { get; set; }
        public string OLdRst1 { get; set; }
        public string OLdRst2 { get; set; }
        public string PlgL { get; set; }
        public string Rn1 { get; set; }
        public string Rn2 { get; set; }
        public string Run1 { get; set; }
        public string Run2 { get; set; }
        public string Slo10 { get; set; }
        public string Slo20 { get; set; }
        public string Spd { get; set; }
        public string VoltsOk1 { get; set; }
        public string VoltsOk2 { get; set; }

        public string LegType { get; set; }

        private static List<string> LegTypes = new List<string> { "Wired", "PSTX LegTwinMtr"};

        public static List<string> GetLegType()
        {
            return LegTypes;
        }

        public void SetType(string type)
        {
            LegType = type;
        }

        public IEnumerator<string> GetEnumerator()
        {
        yield return Amm1 ;
        yield return Amm2 ;
        yield return Auto1 ;
        yield return Auto2 ;
        yield return BrAux1 ;
        yield return BrAux2 ;
        yield return BrTrp1 ;
        yield return BrTrp2 ;
        yield return MtrL ;
        yield return OLdTrp1 ;
        yield return OLdTrp2 ;
        yield return OLdRst1 ;
        yield return OLdRst2 ;
        yield return PlgL ;
        yield return Rn1 ;
        yield return Rn2 ;
        yield return Run1 ;
        yield return Run2 ;
        yield return Slo10 ;
        yield return Slo20 ;
        yield return Spd ;
    }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

    }
}
