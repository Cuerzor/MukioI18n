# MukioI18n

一个基于GetText的翻译插件(?)

## 简介

这是一个基于GetText的翻译插件。

## 工作流程

需要手写一些代码用于搜索游戏内的字符串，调用`MukioPotGenerator`，生成翻译模板文件pot。

翻译人员使用翻译模板文件翻译，翻译完毕后放置在StreamingAssets/i18n/LANG.mo下。

游戏开始的时候调用`MukioI18n.Load(LANG)`加载对应的语言资源，游戏代码中则使用`MukioI18n._("string")`进行翻译。

## 工具类

### TranslateMsg

一个用于标记代码中需要翻译文本的Attribute。用法如下：

```C#
[TranslateMsg]
const string MessageA = "待翻译的文本"; // 标记翻译文本

obj.SetMsg(MukioI18n._(MessageA)); // 调用翻译
```

这么标记后，调用 TranslateMsgAttributeFinder.FindAll() 即可查找代码中所有标记了的翻译文本。

### TranslateComponent<T>

用于翻译UI界面静态字段的组件。

内部有两个需要实现的方法，分别是：
- getKeyInner: 获取此组件需要翻译的文本
- Translate: 翻译这个组件文本

### UITextTranslator

这个是UGUI.Text的翻译组件，实现了上面所述的功能。

