# MukioI18n

一个基于GetText的翻译插件(?)

## 简介

这是一个基于GetText的翻译插件。

## 工作流程

需要手写一些代码用于搜索游戏内的字符串，调用`MukioPotGenerator`，生成翻译模板文件pot。

翻译人员使用翻译模板文件翻译，翻译完毕后放置在StreamingAssets/i18n/LANG.mo下。

游戏开始的时候调用`MukioI18n.Load(LANG)`加载对应的语言资源，游戏代码中则使用`MukioI18n._("string")`进行翻译。

## 工具类

这里应该有一些方便的工具类便于使用的……（