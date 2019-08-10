using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace MukioI18n
{
    [RequireComponent(typeof(Text))]
    public class UITextTranslator : TranslateComponent<Text>
    {
        public override void Translate()
        {
            Component.text = I18n._(Key);
        }

        protected override string getKeyInner()
        {
            return Component.text;
        }
    }

    [System.AttributeUsage(System.AttributeTargets.Class, Inherited = false, AllowMultiple = true)]
    public class TranslateMsgAttribute : System.Attribute
    {
        // See the attribute guidelines at 
        //  http://go.microsoft.com/fwlink/?LinkId=85236
        readonly string message;

        // This is a positional argument
        public TranslateMsgAttribute(string message)
        {
            this.message = message;
        }

        public string Message
        {
            get { return message; }
        }
    }
}
