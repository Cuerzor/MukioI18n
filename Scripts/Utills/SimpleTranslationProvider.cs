using UnityEngine;

using System.IO;
using System.Globalization;

namespace MukioI18n
{
    /// <summary>
    /// 简易的翻译提供器
    /// </summary>
    public class SimpleTranslationProvider : MonoBehaviour, ITranslationProvider
    {
        /// <summary>
        /// 默认载入路径
        /// </summary>
        [SerializeField]
        string folderPath = "i18n";

        /// <summary>
        /// 载入的语言
        /// </summary>
        [SerializeField]
        string[] langs = { "zh-CN", "en-US" };

        /// <summary>
        /// 默认语言
        /// </summary>
        [SerializeField]
        string defaultLang = "zh-CN";

        public I18n i18n { get; } = new I18n();

        void Awake()
        {
            foreach (var lang in langs)
            {
                i18n.Load(Path.Combine(Application.streamingAssetsPath, folderPath), new CultureInfo(lang));
            }
            i18n.SetDefaultLang(new CultureInfo(defaultLang));
        }
    }
}
