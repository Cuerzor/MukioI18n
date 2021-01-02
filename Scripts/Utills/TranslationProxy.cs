using UnityEngine;

namespace MukioI18n
{
    /// <summary>
    /// 简易的翻译代理
    /// </summary>
    public class TranslationProxy : MonoBehaviour, ITranslationProvider
    {
        [SerializeField]
        ITranslationProvider provider;

        public I18n i18n => provider.i18n;
    }
}
