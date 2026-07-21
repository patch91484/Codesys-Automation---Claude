using System.Collections.Generic;

namespace Codesys_Automation.User_Controls
{
    public class GateVFD : ICustomControl
    {
        public string TagName { get; set; }
        public string Comment { get; set; }
        public string OpnL { get; set; }
        public string ClsL { get; set; }
        public string Pct_In { get; set; }
        public string Rn { get; set; }
        public string Rvs { get; set; }
        public string Flt { get; set; }

        public IEnumerator<string> GetEnumerator()
        {
        yield return OpnL ;
        yield return ClsL ;
        yield return Pct_In ;
        yield return Rn ;
        yield return Rvs ;
        yield return Flt ;
    }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
