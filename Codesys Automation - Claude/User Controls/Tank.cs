using System.Collections.Generic;

namespace Codesys_Automation.User_Controls
{
    public class Tank : ICustomControl
    {
        public string TagName { get; set; }
        public string Comment { get; set; }
        public string BtFn1_Auto { get; set; }
        public string BtFn1_BrAux { get; set; }
        public string BtFn1_BrTrp { get; set; }
        public string BtFn1_OLdTrp { get; set; }
        public string BtFn1_OLdRst { get; set; }
        public string BtFn1_Rn { get; set; }
        public string BtFn1_Run { get; set; }
        public string BtFn1_VoltsOk { get; set; }
        public string BtFn2_Auto { get; set; }
        public string BtFn2_BrAux { get; set; }
        public string BtFn2_BrTrp { get; set; }
        public string BtFn2_OLdTrp { get; set; }
        public string BtFn2_OLdRst { get; set; }
        public string BtFn2_Rn { get; set; }
        public string BtFn2_Run { get; set; }
        public string BtFn2_VoltsOk { get; set; }
        public string BtFn3_Auto { get; set; }
        public string BtFn3_BrAux { get; set; }
        public string BtFn3_BrTrp { get; set; }
        public string BtFn3_OLdTrp { get; set; }
        public string BtFn3_OLdRst { get; set; }
        public string BtFn3_Rn { get; set; }
        public string BtFn3_Run { get; set; }
        public string BtFn3_VoltsOk { get; set; }
        public string BtFn4_Auto { get; set; }
        public string BtFn4_BrAux { get; set; }
        public string BtFn4_BrTrp { get; set; }
        public string BtFn4_OLdTrp { get; set; }
        public string BtFn4_OLdRst { get; set; }
        public string BtFn4_Rn { get; set; }
        public string BtFn4_Run { get; set; }
        public string BtFn4_VoltsOk { get; set; }
        public string BtFn5_Auto { get; set; }
        public string BtFn5_BrAux { get; set; }
        public string BtFn5_BrTrp { get; set; }
        public string BtFn5_OLdTrp { get; set; }
        public string BtFn5_OLdRst { get; set; }
        public string BtFn5_Rn { get; set; }
        public string BtFn5_Run { get; set; }
        public string BtFn5_VoltsOk { get; set; }
        public string BtFn6_Auto { get; set; }
        public string BtFn6_BrAux { get; set; }
        public string BtFn6_BrTrp { get; set; }
        public string BtFn6_OLdTrp { get; set; }
        public string BtFn6_OLdRst { get; set; }
        public string BtFn6_Rn { get; set; }
        public string BtFn6_Run { get; set; }
        public string BtFn6_VoltsOk { get; set; }
        public string TpFns_BrAux { get; set; }
        public string TpFns_BrTrp { get; set; }
        public string TpFns_OLdTrp { get; set; }
        public string TpFns_Rn { get; set; }
        public string TpFns_Run { get; set; }
        public string TpFns_AllRun { get; set; }
        public string TpFns_VoltsOk { get; set; }
        public string FlSnsr { get; set; }
        public string LvlSnsr { get; set; }
        public int NumOfFans { get; set; }

        public string FanType { get; set; }

        private static List<string> FanTypes = new List<string> { "Wired Fans", "PSTX Fans", "C445 Fans", "DG1 Fans" };

        public static List<string> GetFanType()
        {
            return FanTypes;
        }

        public void SetType(string type)
        {
            FanType = type;
        }

        public IEnumerator<string> GetEnumerator()
        {
        yield return BtFn1_Auto ;
        yield return BtFn1_BrAux ;
        yield return BtFn1_BrTrp ;
        yield return BtFn1_OLdTrp ;
        yield return BtFn1_OLdRst ;
        yield return BtFn1_Rn ;
        yield return BtFn1_Run ;
        yield return BtFn2_Auto ;
        yield return BtFn2_BrAux ;
        yield return BtFn2_BrTrp ;
        yield return BtFn2_OLdTrp ;
        yield return BtFn2_OLdRst ;
        yield return BtFn2_Rn ;
        yield return BtFn2_Run ;
        yield return BtFn3_Auto ;
        yield return BtFn3_BrAux ;
        yield return BtFn3_BrTrp ;
        yield return BtFn3_OLdTrp ;
        yield return BtFn3_OLdRst ;
        yield return BtFn3_Rn ;
        yield return BtFn3_Run ;
        yield return BtFn4_Auto ;
        yield return BtFn4_BrAux ;
        yield return BtFn4_BrTrp ;
        yield return BtFn4_OLdTrp ;
        yield return BtFn4_OLdRst ;
        yield return BtFn4_Rn ;
        yield return BtFn4_Run ;
        yield return BtFn5_Auto ;
        yield return BtFn5_BrAux ;
        yield return BtFn5_BrTrp ;
        yield return BtFn5_OLdTrp ;
        yield return BtFn5_OLdRst ;
        yield return BtFn5_Rn ;
        yield return BtFn5_Run ;
        yield return BtFn6_Auto ;
        yield return BtFn6_BrAux ;
        yield return BtFn6_BrTrp ;
        yield return BtFn6_OLdTrp ;
        yield return BtFn6_OLdRst ;
        yield return BtFn6_Rn ;
        yield return BtFn6_Run ;
        yield return TpFns_BrAux ;
        yield return TpFns_BrTrp ;
        yield return TpFns_OLdTrp ;
        yield return TpFns_Rn ;
        yield return TpFns_Run ;
        yield return TpFns_AllRun ;
        yield return FlSnsr ;
        yield return LvlSnsr ;
    }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

    }

}
