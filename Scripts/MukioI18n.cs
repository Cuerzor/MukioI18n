using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using NGettext;
using System.Globalization;
using System.IO;
using System;

namespace MukioI18n
{
    public class I18n
    {
        /// <summary>
        /// 载入一个目录下的指定语言的翻译文件
        /// </summary>
        /// <param name="directory"></param>
        /// <param name="culture"></param>
        public void Load(string directory, CultureInfo culture)
        {
            var fullPath = Path.Combine(directory, culture.Name + ".mo");
            if (!File.Exists(fullPath))
            {
                fullPath = Path.Combine(directory, culture.Name.Replace("-", "_") + ".mo");
            }
            if (!File.Exists(fullPath))
            {
                throw new FileNotFoundException($"没有找到语言{culture}对应的文件。路径：{fullPath}", fullPath);
            }

            LoadFile(fullPath, culture);
        }

        /// <summary>
        /// 加载一个语言翻译文件
        /// </summary>
        /// <param name="file"></param>
        /// <param name="culture"></param>
        public void LoadFile(string file, CultureInfo culture)
        {
            using (var stream = File.OpenRead(file))
            {
                var catalog = new Catalog(stream, culture);
                if (!Catalogs.ContainsKey(culture.Name))
                {
                    Catalogs.Add(culture.Name, catalog);
                }
                else
                {
                    Debug.LogWarning("重复载入了语言文件");
                    Catalogs[culture.Name] = catalog;
                }
            }
        }

        /// <summary>
        /// 在默认的目录中载入一个语言文件
        /// </summary>
        /// <param name="culture"></param>
        public void Load(CultureInfo culture)
        {
            Load(Path.Combine(Application.streamingAssetsPath, "i18n"), culture);
        }

        /// <summary>
        /// 添加一个空的Catalog
        /// </summary>
        /// <param name="culture"></param>
        public void AddEmpty(CultureInfo culture)
        {
            var catalog = new Catalog(culture);
            if (!Catalogs.ContainsKey(culture.Name))
            {
                Catalogs.Add(culture.Name, catalog);
            }
        }

        Dictionary<string, ICatalog> Catalogs = new Dictionary<string, ICatalog>();
        
        /// <summary>
        /// 获取指定语言的翻译信息
        /// </summary>
        /// <param name="info"></param>
        /// <returns></returns>
        public ICatalog GetCatalog(CultureInfo info)
        {
            return Catalogs[info.Name];
        }

        /// <summary>
        /// 获取默认语言的翻译信息
        /// </summary>
        /// <returns></returns>
        public ICatalog GetCatalog()
        {
            if (!Catalogs.ContainsKey(defaultLang.Name))
            {
                Debug.LogError($"尝试访问语言{defaultLang.Name}，但未找到");
                return new Catalog();
            }
            return Catalogs[defaultLang.Name];
        }

        CultureInfo defaultLang = null;

        /// <summary>
        /// 设置默认语言
        /// </summary>
        /// <param name="info"></param>
        public void SetDefaultLang(CultureInfo info)
        {
            defaultLang = info;
            OnLanguageChange?.Invoke();
        }

        /// <summary>
        /// 默认语言发生改变
        /// </summary>
        public event Action OnLanguageChange;

        /// <summary>
        /// 翻译
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public string _(string text)
        {
            return GetCatalog().GetString(text);
        }

        /// <summary>
        /// 翻译
        /// </summary>
        /// <param name="text">带有占位符的源文本，占位符为%s或者%1,%2...</param>
        /// <param name="args">替换翻译文本内的占位符</param>
        /// <returns></returns>
        public string _(string text, params object[] args)
        {
            return GetCatalog().GetString(text, args);
        }

        /// <summary>
        /// 复数形式的翻译
        /// </summary>
        /// <param name="text"></param>
        /// <param name="pluralText"></param>
        /// <param name="n"></param>
        /// <returns></returns>
        public string _n(string text, string pluralText, long n)
        {
            return GetCatalog().GetPluralString(text, pluralText, n);
        }

        public string _n(string text, string pluralText, long n, params object[] args)
        {
            return GetCatalog().GetPluralString(text, pluralText, n, args);
        }

        /// <summary>
        /// 带上下文的翻译
        /// </summary>
        /// <param name="context"></param>
        /// <param name="text"></param>
        /// <returns></returns>
        public string _p(string context, string text)
        {
            return GetCatalog().GetParticularString(context, text);
        }

        public string _p(string context, string text, params object[] args)
        {
            return GetCatalog().GetParticularString(context, text, args);
        }
        /// <summary>
        /// 带上下文和复数形式的翻译
        /// </summary>
        /// <param name="context"></param>
        /// <param name="text"></param>
        /// <param name="pluralText"></param>
        /// <param name="n"></param>
        /// <returns></returns>
        public string _pn(string context, string text, string pluralText, long n)
        {
            return GetCatalog().GetParticularPluralString(context, text, pluralText, n);
        }

        public string _pn(string context, string text, string pluralText, long n, params object[] args)
        {
            return GetCatalog().GetParticularPluralString(context, text, pluralText, n, args);
        }
    }
}

