using UnityEngine;
using System;
using System.Text;

namespace MukioI18n
{
    public interface ITranslateComponent
    {
        string Key { get; }
        string Path { get; }
    }

    public abstract class TranslateComponent<T> : MonoBehaviour, ITranslateComponent where T : MonoBehaviour
    {
        T _component = null;
        public T Component
        {
            get
            {
                if (_component == null)
                    _component = GetComponent<T>();
                return _component;
            }
        }

        string _key = null;
        public string Key
        {
            get
            {
                if (_key == null)
                    _key = getKeyInner();
                return _key;
            }
        }

        abstract protected string getKeyInner();

        public abstract void Translate();

        private void Awake()
        {
            _key = getKeyInner();
            I18n.Instance.OnLanguageChange += tryTranslate;
        }

        void OnDestroy()
        {
            I18n.Instance.OnLanguageChange -= tryTranslate;
        }

        void tryTranslate()
        {
            if (gameObject != null)
                Translate();
        }

        private void Start()
        {
            Translate();
        }

        public virtual string Path
        {
            get
            {
                StringBuilder sb = new StringBuilder();

                Transform tr = transform;
                do
                {
                    sb.Insert(0, tr.name);
                    sb.Insert(0, "/");
                } while (tr = tr.parent);

                return sb.ToString();
            }
        }
    }
}
