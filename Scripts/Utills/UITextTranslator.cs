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
            Component.text = provider.i18n._(Key);
        }

        protected override string getKeyInner()
        {
            return Component.text;
        }
    }
}
