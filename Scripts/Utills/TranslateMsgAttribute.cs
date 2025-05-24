using System.IO;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace MukioI18n
{
    /// <summary>
    /// 翻译标志
    /// </summary>
    [System.AttributeUsage(System.AttributeTargets.Field, Inherited = false, AllowMultiple = false)]
    public class TranslateMsgAttribute : System.Attribute
    {
        readonly string comment = null;
        readonly string context = null;
        readonly string reference = null;
        readonly string plural = null;
        readonly bool selfPlural = false;

        /// <summary>
        /// 将此字符串标记为翻译源字符串。
        /// 
        /// 带上下文的字符串需要使用 _p 方法提供上下文翻译。
        /// </summary>
        /// <param name="comment">注释</param>
        /// <param name="context">上下文</param>
        public TranslateMsgAttribute(
            string comment = null, 
            string context = null,
            string plural = null,
            bool selfPlural = false,
            [CallerLineNumber] int callingFileLineNumber = 0,
            [CallerFilePath] string callingFilePath = ""
        )
        {
            this.comment = comment;
            this.context = context;
            this.plural = plural;
            this.selfPlural = selfPlural;
            reference = Path.GetRelativePath(Application.dataPath, callingFilePath) + ":" + callingFileLineNumber;
        }

        public string Comment => comment;

        public string Reference => reference;

        public string Context => context;

        public string Plural => plural;

        public bool SelfPlural => selfPlural;
    }
}
