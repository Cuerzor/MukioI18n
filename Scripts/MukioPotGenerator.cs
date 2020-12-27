using System.Collections.Generic;
using System;
using System.Text;
using System.IO;

namespace MukioI18n
{
    public class MukioPotGenerator
    {
        bool removeDuplicate = true;
        HashSet<string> keySet = new HashSet<string>();
        public MukioPotGenerator(string projectName, string teamName, bool allowDup = false)
        {
            AddInitialHeader(projectName, teamName);
            removeDuplicate = !allowDup;
        }
        public void AddString(string msg)
        {
            AddString(new PotTranslate(msg));
        }

        public void AddString(string msg, string source)
        {
            AddString(new PotTranslate(msg) { Reference = source });
        }

        public void AddString(PotTranslate tr)
        {
            if (keySet.Contains(tr.MsgID) && removeDuplicate)
            {
                return;
            }

            keySet.Add(tr.MsgID);
            addString(tr);
        }

        void addString(PotTranslate tr)
        {
            entries.Add(tr);
        }

        public void AddHeader(string key, string value)
        {
            AddHeader(new PotHeader(key, value));
        }

        public void AddHeader(PotHeader header)
        {
            entries.Add(header);
        }

        public void AddInitialHeader(string projectName, string teamName)
        {
            addString(new PotTranslate("") { Flag = "fuzzy" });
            AddHeader("Project-Id-Version", projectName);
            // HACK
            AddHeader("POT-Creation-Date", DateTime.Now.ToString("yyyy-MM-dd hh:mmzz") + "00");
            AddHeader("Language-Team", teamName);
            AddHeader("Language", "zh_CN");
            AddHeader("Content-Type", "text/plain; charset=UTF-8");
            AddHeader("Content-Transfer-Encoding", "8bit");
            AddHeader("Plural-Forms", "nplurals=2; plural=n != 1;");
            AddHeader("X-Poedit-KeywordsList", "GetString;GetPluralString:1,2;GetParticularString:1c,2;GetParticularPluralString:1c,2,3;_;_n:1,2;_p:1c,2;_pn:1c,2,3");
        }

        public void WriteOut(string path)
        {
            var dir = Path.GetDirectoryName(path);
            if (!Directory.Exists(dir))
                Directory.CreateDirectory(dir);

            bool headerFlag = false;
            
            using (var stream = File.Open(path, FileMode.Create))
            {
                using (StreamWriter streamWriter = new StreamWriter(stream, Encoding.UTF8))
                {
                    foreach (var item in entries)
                    {
                        // HACK: 在Header后面添加一行换行
                        if (headerFlag && !(item is PotHeader))
                            streamWriter.WriteLine("");

                        streamWriter.WriteLine(item.ToString());

                        headerFlag = item is PotHeader;
                    }
                }
            }
        }

        List<PotEntry> entries = new List<PotEntry>();
    }

    public abstract class PotEntry { }

    public class PotHeader : PotEntry
    {
        public string Key;
        public string Value;

        public override string ToString()
        {
            return $"\"{Key}: {Value}\\n\"";
        }

        public PotHeader() { }
        public PotHeader(string key, string value)
        {
            Key = key;
            Value = value;
        }
    }

    public class PotTranslate : PotEntry
    {
        /// <summary>
        /// 翻译标签（原文）
        /// </summary>
        public string MsgID = null;
        /// <summary>
        /// 参考来源
        /// </summary>
        public string Reference = null;
        /// <summary>
        /// 注释
        /// </summary>
        public string Comment = null;
        /// <summary>
        /// （特殊）标志
        /// </summary>
        public string Flag = null;

        /// <summary>
        /// 新建一个翻译条目
        /// </summary>
        /// <param name="textID">翻译内容</param>
        public PotTranslate(string textID)
        {
            MsgID = textID;
        }
        /// <summary>
        /// 新建一个翻译条目
        /// </summary>
        /// <param name="textID">翻译内容</param>
        /// <param name="reference">参考用上下文</param>
        public PotTranslate(string textID, string reference)
        {
            MsgID = textID;
            Reference = reference;
        }
        /// <summary>
        /// 新建一个翻译条目
        /// </summary>
        /// <param name="textID">翻译内容</param>
        /// <param name="reference">参考上下文</param>
        /// <param name="comment">注释</param>
        public PotTranslate(string textID, string reference, string comment)
        {
            MsgID = textID;
            Reference = reference;
            Comment = comment;
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            if (!string.IsNullOrEmpty(Comment))
            {
                sb.Append("# ");
                sb.Append(Comment);
                sb.Append("\n");
            }
            if (!string.IsNullOrEmpty(Flag))
            {
                sb.Append("#, ");
                sb.Append(Flag);
                sb.Append("\n");
            }
            if (!string.IsNullOrEmpty(Reference))
            {
                sb.Append("#: ");
                sb.Append(Reference);
                sb.Append("\n");
            }

            sb.Append("msgid ");
            appendStr(sb, MsgID);
            sb.Append("msgstr \"\"\n");

            return sb.ToString();
        }

        private void appendStr(StringBuilder sb, string str)
        {
            if (str.Contains("\n"))
            {
                sb.Append("\"\"\n");
                var strs = str.Split('\n');
                for (int i = 0; i < strs.Length; i++)
                {
                    sb.Append("\"");
                    sb.Append(strs[i]);
                    if (i < strs.Length - 1 || str.EndsWith("\n")) sb.Append("\\n");
                    sb.Append("\"\n");
                }
            }
            else
            {
                sb.Append("\"");
                sb.Append(str);
                sb.Append("\"\n");
            }
        }
    }
}

