namespace MukioI18n
{
    /// <summary>
    /// 翻译标志
    /// </summary>
    [System.AttributeUsage(System.AttributeTargets.Field, Inherited = false, AllowMultiple = false)]
    public class TranslateMsgAttribute : System.Attribute
    {
        readonly string comment = null;
        readonly string reference = null;

        /// <summary>
        /// 将此字符串标记为翻译源字符串
        /// </summary>
        public TranslateMsgAttribute() { }
        /// <summary>
        /// 将此字符串标记为翻译源字符串
        /// </summary>
        /// <param name="comment">注释</param>
        public TranslateMsgAttribute(string comment)
        {
            this.comment = comment;
        }
        /// <summary>
        /// 将此字符串标记为翻译源字符串
        /// </summary>
        /// <param name="comment">注释</param>
        /// <param name="reference">上下文</param>
        public TranslateMsgAttribute(string comment, string reference)
        {
            this.comment = comment;
            this.reference = reference;
        }

        public string Comment => comment;

        public string Reference => reference;
    }
}
