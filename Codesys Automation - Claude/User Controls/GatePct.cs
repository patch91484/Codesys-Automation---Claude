using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Codesys_Automation.User_Controls
{
    internal class GatePct : ICustomControl
    {
        public string TagName { get; set; }
        public string Comment { get; set; }
        public string OpnL { get; set; }
        public string ClsL { get; set; }
        public string Pct_In { get; set; }
        public string Opn { get; set; }
        public string Cls { get; set; }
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
        yield return OpnL ;
        yield return ClsL ;
        yield return Pct_In ;
        yield return Opn ;
        yield return Cls ;
    }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

    }
}
