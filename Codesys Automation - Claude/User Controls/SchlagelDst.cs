using System.Collections.Generic;

namespace Codesys_Automation.User_Controls
{
    public class SchlagelDst : ICustomControl
    {
        public string TagName { get; set; }
        public string Comment { get; set; }

        public IEnumerator<string> GetEnumerator()
        {
            yield return TagName;
        }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
