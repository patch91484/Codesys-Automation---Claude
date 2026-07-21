using System.Collections.Generic;

namespace Codesys_Automation.User_Controls
{
    public class DstLimits : ICustomControl
    {
        public string TagName { get; set; }
        public string Comment { get; set; }
        public string Pos1L { get; set; }
        public string Pos2L { get; set; }
        public string Pos3L { get; set; }
        public string Pos4L { get; set; }
        public string Pos5L { get; set; }
        public string Pos6L { get; set; }
        public string Pos7L { get; set; }
        public string Pos8L { get; set; }
        public string Pos9L { get; set; }
        public string Pos10L { get; set; }
        public string Pos11L { get; set; }
        public string Pos12L { get; set; }
        public string Pos13L { get; set; }
        public string Pos14L { get; set; }
        public string Pos15L { get; set; }
        public string Pos16L { get; set; }
        public string Pos17L { get; set; }
        public string Pos18L { get; set; }
        public string Pos19L { get; set; }
        public string Pos20L { get; set; }
        public string Rn { get; set; }
        public string Run { get; set; }
        public string VoltsOk { get; set; }

        public IEnumerator<string> GetEnumerator()
        {
        yield return Pos1L ;
        yield return Pos2L ;
        yield return Pos3L ;
        yield return Pos4L ;
        yield return Pos5L ;
        yield return Pos6L ;
        yield return Pos7L ;
        yield return Pos8L ;
        yield return Pos9L ;
        yield return Pos10L ;
        yield return Pos11L ;
        yield return Pos12L ;
        yield return Pos13L ;
        yield return Pos14L ;
        yield return Pos15L ;
        yield return Pos16L ;
        yield return Pos17L ;
        yield return Pos18L ;
        yield return Pos19L ;
        yield return Pos20L ;
        yield return Rn ;
    }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

    }

}
