using System.Collections.Generic;

namespace Codesys_Automation.User_Controls
{
    public class Fan : ICustomControl
    {
        public string TagName { get; set; }
        public string Comment { get; set; }
        public string Auto { get; set; }
        public string BrAux { get; set; }
        public string BrTrp { get; set; }
        public string OLdTrp { get; set; }
        public string OLdRst { get; set; }
        public string Rn { get; set; }
        public string Run { get; set; }
        public string VoltsOk { get; set; }

        public string FanType { get; set; }

        private static List<string> FanTypes = new List<string> { "Wired", "PSTX", "C445", "DG1" };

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
        yield return Auto ;
        yield return BrAux ;
        yield return BrTrp ;
        yield return OLdTrp ;
        yield return OLdRst ;
        yield return Rn ;
        yield return Run ;
    }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
