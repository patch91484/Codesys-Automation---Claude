using System.Collections.Generic;

namespace Codesys_Automation.User_Controls
{
    public class GateOC4Lmt : ICustomControl
    {
        public string TagName { get; set; }
        public string Comment { get; set; }
        public string Opn { get; set; }
        public string Cls { get; set; }
        public string MstOpnL { get; set; }
        public string MstClsL { get; set; }
        public string SlvOpnL { get; set; }
        public string SlvClsL { get; set; }
        public string GateType { get; set; }
        public int Node { get; set; }
        public int Slot { get; set; }

        private static List<string> GateTypes = new List<string> { "Wired", "IFS" };

        public static List<string> GetGateType()
        {
            return GateTypes;
        }

        public void SetType(string type)
        {
            GateType = type;
        }

        public IEnumerator<string> GetEnumerator()
        {
        yield return Opn ;
        yield return Cls ;
        yield return MstOpnL ;
        yield return MstClsL ;
        yield return SlvOpnL ;
        yield return SlvClsL ;
    }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

    }
}
