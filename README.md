# ColorPickerUI

[![NuGet](https://img.shields.io/nuget/v/ColorPickerUI?logo=nuget&label=NuGet)](https://www.nuget.org/packages/ColorPickerUI)![.NET 8](https://img.shields.io/badge/.NET-8.0%20Windows-blue?logo=dotnet) ![License](https://img.shields.io/badge/License-MIT-green?logo=opensourceinitiative)

![Project Logo](https://i.ibb.co/PG8qdj5W/Color-Picker-UI-200x200.png)

![HSV interface](https://i.ibb.co/KgZmj6s/app-hsv-450.jpg) ![RGB interface](https://i.ibb.co/RTP14XtC/app-rgb-450.jpg)

A customizable color picker control for WPF applications.

[English](#english) | [Русский](#русский)



# English

**ColorPickerUI** is a WPF color picker library that provides an intuitive interface for selecting and editing colors.

It supports HSV and RGB color models, HEX input, alpha transparency, customizable preset color palettes, color copying, screen color picking, dark and light themes and localization.

## Features

- **HSV color model** — adjust Hue, Saturation, and Value.
- **RGB color model** — edit Red, Green, and Blue values.
- **Alpha channel** — control color transparency.
- **HEX input** — enter colors using hexadecimal values.
- **Color copying** — copy the selected color in HEX, RGB, orARGB format.
- **Screen eyedropper** — pick colors directly from anywhere on the screen using a magnifier with pixel grid.
- **Preset color palettes** — choose from predefined color collections.
- **Custom palettes** — provide your own collection of preset colors.
- **Preset shapes** — choose between square and circular color previews.
- **Preset sizes** — choose the size of preset color previews.
- **Color preview** — display the currently selected color.
- **Dark and Light themes** — customize the appearance of the control.
- **Localization** — English, Russian, and Ukrainian interface languages.
- **Automatic language detection** — detect the application UI language.
- **External control of theme and language** — configure the control through properties and data binding.
- **Two-way data binding** — bind the selected color to your ViewModel.
- **XML documentation** — IntelliSense descriptions for public API members.


## Requirements

- Windows

- .NET 8.0 or later

- WPF application


## Installation

Install the package from NuGet:

```powershell
Install-Package ColorPickerUI
```

Or using the .NET CLI:

```bash
dotnet add package ColorPickerUI
```


## Getting Started

### 1. Add the namespace

In your XAML file:

```xml
xmlns:controls="clr-namespace:ColorPickerUI.Controls;assembly=ColorPickerUI"
```

or in your code-behind:

```csharp
using ColorPickerUI.Controls;
```

### 2. Add the ColorPicker control

```xml
<controls:ColorPicker Width="342" Height="665"
SelectedColor="{Binding SelectedColor, Mode=TwoWay}" />
```

### 3. Bind the selected color

In your ViewModel:

```csharp
using System.Windows.Media;
public class MainViewModel
{
    public Color SelectedColor { get; set; } = Colors.DodgerBlue;
}
```

The `SelectedColor` property supports two-way binding, allowing changes in the color picker to be reflected in your ViewModel.

## Customization

ColorPickerUI provides several properties for customizing the control.

| Property                   | Description                                            |
| -------------------------- | ------------------------------------------------------ |
| `SelectedColor`            | Gets or sets the currently selected color.             |
| `ShowPresetColors`         | Controls the visibility of preset colors.              |
| `ShowPreviewSelectedColor` | Controls the visibility of the selected color preview. |
| `Palette`                  | Selects the preset color palette.                      |
| `PresetColorShape`         | Sets the shape of preset color previews.               |
| `PresetColorSize`          | Sets the size of preset color previews.                |
| `PresetCustomColors`       | Provides a custom collection of preset colors.         |
| `Theme`                    | Gets or sets the visual theme
| `PickerLanguage`           | Gets or sets the interface language

### Available palettes

- `Classic`

- `Material`

- `Pastel`

- `Grayscale`

- `Extended`

- `Custom`

### Preset color shapes

- `Circle`

- `Square`
### Preset color sizes
- `Small`
- `Normal`
- `Large`

### Themes
- `Dark`
- `Light`

Set the theme directly in XAML:
```xml
<controls:ColorPicker
    Theme="Light"
    SelectedColor="{Binding SelecctedColor}">
```

Or bind it to a ViewModel property:
```xml
<controls:ColorPicker
    Theme="{Binding SelectedTheme}"
    SelectedColor="{Binding SelectedColor}" />
```
The default theme is Dark.

#### _Available themes_

The AvailableThemes property provides theme options with display names localized according to the current PickerLanguage of the ColorPicker instance.

```xml
<controls:ColorPicker
    x:Name="ColorPickerControl"
    PickerLanguage="{Binding SelectedLanguage}"
    Theme="{Binding SelectedTheme}"/>
```

You can use this collection in a ComboBox:

```xml
<ComboBox
    ItemsSource="{Binding AvailableThemes, ElementName=ColorPickerControl}"
    DisplayMemberPath="DisplayName"
    SelectedValuePath="Theme"
    SelectedValue="{Binding SelectedTheme, Mode=TwoWay}" />
```

Theme names are updated automatically when the selected language changes.

### Localization

- Auto
- English
- Russian
- Ukrainian

The default language is Auto. In this mode, the ColorPicker detects the application's UI culture and selects a supported language. English is used as a fallback when the application language is not supported.

You can set the language directly:
```xml
<controls:ColorPicker
    PickerLanguage="Russian" />
```

Or bind it to a ViewModel property:
```xml
<controls:ColorPicker
    PickerLanguage="{Binding SelectedLanguage}" />
```

#### _Available languages_

The library provides a ready-to-use list of supported languages through the static AvailableLanguages property.

```csharp
var languages = ColorPicker.AvailableLanguages;
```

This list contains language identifiers and their display names. You do not need to create your own language collection.

Example ComboBox:

```xml
<ComboBox
    ItemsSource="{x:Static controls:ColorPicker.AvailableLanguages}"
    DisplayMemberPath="DisplayName"
    SelectedValuePath="Language"
    SelectedValue="{Binding SelectedLanguage, Mode=TwoWay}" />
```


## Example

```xml
<controls:ColorPicker Width="342" Height="665"
    SelectedColor="{Binding SelectedColor, Mode=TwoWay}"
    ShowPresetColors="Visible"
    ShowPreviewSelectedColor="Visible"
    Palette="Material"
    PresetColorShape="Circle"
    PresetColorSize="Large"
    Theme="Dark"
    PickerLanguage="Auto"/>
```
### Custom preset colors
Set up a custom collection of predefined colors using the PresetCustomColors property.
In your XAML file:
```xml
<controls:ColorPicker
    Width="342"
    Height="665"
    Palette="Custom"
    PresetColorShape="Circle">
    <controls:ColorPicker.PresetCustomColors>
        <Color>Red</Color>
        <Color>Orange</Color>
        <Color>Yellow</Color>
        <Color>Green</Color>
        <Color>Blue</Color>
        <Color>Purple</Color>
    </controls:ColorPicker.PresetCustomColors>
</controls:ColorPicker>
```

or in your code-behind:

```csharp
using System.Collections.ObjectModel;
using System.Windows.Media;
using ColorPickerUI.Controls;
using ColorPickerUI.Enums;

var picker = new ColorPicker();

picker.Palette = ColorPaletteType.Custom;
picker.PresetCustomColors = new ObservableCollection<Color>
{
    Colors.Red,
    Colors.Orange,
    Colors.Yellow,
    Colors.Green,
    Colors.Blue,
    Colors.Purple
};
```

## Demo Application

The repository includes a demo WPF application that demonstrates how to use and customize the ColorPicker control, including themes and localization.

## License

This project is licensed under the [MIT License](LICENSE).

# Русский
**ColorPickerUI** — библиотека с настраиваемым элементом управления для выбора цвета в WPF-приложениях.

Она предоставляет удобный интерфейс для выбора и редактирования цветов, поддерживает цветовые модели HSV и RGB, ввод HEX-кода, прозрачность, настраиваемые палитры готовых цветов, копирование цвета и выбор цвета непосредственно с экрана, тёмную и светлую темы, и локализацию.

## Возможности
- **Модель HSV** — настройка Hue, Saturation и Value.
- **Модель RGB** — настройка компонентов Red, Green и Blue.
- **Альфа-канал** — управление прозрачностью цвета.
- **Ввод HEX** — ввод цвета в шестнадцатеричном формате.
- **Копирование цвета** — копирование выбранного цвета в форматах HEX, RGB и ARGB.
- **Экранная пипетка** — выбор цвета из любой области экрана с помощью увеличительной лупы и сетки пикселей.
- **Готовые палитры** — выбор из предустановленных наборов цветов.
- **Пользовательские палитры** — возможность задать собственную коллекцию цветов.
- **Форма образцов цветов** — квадратные или круглые элементы.
- **Размер образцов цветов** — малый, обычный или большой.
- **Предварительный просмотр** — отображение выбранного цвета.
- **Тёмная и светлая темы** — настройка внешнего вида элемента управления.
- **Локализация** — английский, русский и украинский языки интерфейса.
- **Автоматическое определение языка** — использование языка интерфейса приложения.
- **Внешнее управление темой и языком** — настройка через свойства и привязку данных.
- **Двусторонняя привязка данных** — поддержка Binding с ViewModel.
- **XML-документация** — описания публичного API для IntelliSense.

## Требования
- Windows
- .NET 8.0
- WPF-приложение

## Установка
Установить пакет можно через NuGet:
```powershell
Install-Package ColorPickerUI
```
Или через .NET CLI:
```bash
dotnet add package ColorPickerUI
```

## Начало работы
### 1. Добавьте пространство имён
В XAML-файле добавьте:
```xml
xmlns:controls="clr-namespace:ColorPickerUI.Controls;assembly=ColorPickerUI"
```

или в code-behind:

```csharp
using ColorPickerUI.Controls;
```
### 2. Добавьте элемент ColorPicker
```xml
<controls:ColorPicker Width="342" Height="665"
SelectedColor="{Binding SelectedColor, Mode=TwoWay}" />
```
### 3. Привяжите выбранный цвет
В ViewModel:
```csharp
using System.Windows.Media;
public class MainViewModel
{
    public Color SelectedColor { get; set; } = Colors.DodgerBlue;
}
```
Свойство `SelectedColor` поддерживает двустороннюю привязку данных. Изменения цвета в ColorPicker будут передаваться в ViewModel.

## Настройка

| Свойство                   | Описание                                                            |
| -------------------------- | ------------------------------------------------------------------- |
| `SelectedColor`            | Получает или задаёт выбранный цвет                                 |
| `ShowPresetColors`         | Управляет видимостью готовых цветов                                |
| `ShowPreviewSelectedColor` | Управляет отображением предварительного просмотра выбранного цвета |
| `Palette`                  | Выбирает палитру готовых цветов                                    |
| `PresetColorShape`         | Задаёт форму образцов цветов                                       |
| `PresetColorSize`          | Задаёт размер образцов цветов                                      |
| `PresetCustomColors`       | Позволяет задать собственную коллекцию цветов                      |
| `Theme`                    | Получает или задаёт тему оформления
| `PickerLanguage`           | Получает или задаёт язык интерфейса

### Доступные палитры
- `Classic`
- `Material`
- `Pastel`
- `Grayscale`
- `Extended`
- `Custom`
### Форма образцов цветов
- `Circle` — круглая.
- `Square` — квадратная.
### Размер образцов цветов
- `Small` — малый.
- `Normal` — обычный.
- `Large` — большой.

### Темы оформления
- `Dark`
- `Light`

Установить тему можно непосредственно в XAML:

```xml
<controls:ColorPicker
    Theme="Light"
    SelectedColor="{Binding SelectedColor}" />
```

Или использовать привязку к свойству ViewModel:

```xml
<controls:ColorPicker
    Theme="{Binding SelectedTheme}"
    SelectedColor="{Binding SelectedColor}" />
```

По умолчанию используется тёмная тема (Dark).

#### _Доступные темы_

Свойство AvailableThemes предоставляет список тем с локализованными названиями в соответствии с текущим PickerLanguage конкретного экземпляра ColorPicker.

```xml
<controls:ColorPicker
    x:Name="ColorPickerControl"
    PickerLanguage="{Binding SelectedLanguage}"
    Theme="{Binding SelectedTheme}" />
```

Использовать список можно, например, в ComboBox:

```xml
<ComboBox
    ItemsSource="{Binding AvailableThemes, ElementName=ColorPickerControl}"
    DisplayMemberPath="DisplayName"
    SelectedValuePath="Theme"
    SelectedValue="{Binding SelectedTheme, Mode=TwoWay}" />
```

Названия тем автоматически обновляются при изменении выбранного языка.

### Локализация

- Auto — автоматическое определение.
- English — английский.
- Russian — русский.
- Ukrainian — украинский.

По умолчанию используется Auto. В этом режиме ColorPicker определяет язык интерфейса приложения и выбирает соответствующую локализацию. Если язык приложения не поддерживается, используется английский.

Язык можно задать непосредственно:

```xml
<controls:ColorPicker
    PickerLanguage="Russian" />
```

Или использовать привязку к свойству ViewModel:

```xml
<controls:ColorPicker
    PickerLanguage="{Binding SelectedLanguage}" />
```

#### _Доступные языки_

Библиотека предоставляет готовый список поддерживаемых языков через статическое свойство AvailableLanguages.

```csharp
var languages = ColorPicker.AvailableLanguages;
```

Список содержит идентификаторы языков и их отображаемые названия. Разработчику не нужно самостоятельно создавать коллекцию языков.

Пример использования ComboBox:

```xml
<ComboBox
    ItemsSource="{x:Static controls:ColorPicker.AvailableLanguages}"
    DisplayMemberPath="DisplayName"
    SelectedValuePath="Language"
    SelectedValue="{Binding SelectedLanguage, Mode=TwoWay}" />
```

## Пример
```xml
<controls:ColorPicker Width="342" Height="665"
    SelectedColor="{Binding SelectedColor, Mode=TwoWay}"
    ShowPresetColors="Visible"
    ShowPreviewSelectedColor="Visible"
    Palette="Material"
    PresetColorShape="Circle"
    PresetColorSize="Large"
    Theme="Dark"
    PickerLanguage="Auto" />
```
Установить собственную коллекцию готовых цветов с помощью свойства PresetCustomColors.
В XAML-файле добавьте:
```xml
<controls:ColorPicker Width="342" Height="665"
    Palette="Custom"
    PresetColorShape="Circle">
    <controls:ColorPicker.PresetCustomColors>
        <Color>Red</Color>
        <Color>Orange</Color>
        <Color>Yellow</Color>
        <Color>Green</Color>
        <Color>Blue</Color>
        <Color>Purple</Color>
    </controls:ColorPicker.PresetCustomColors>
</controls:ColorPicker>
```

или в code-behind:

```csharp
using System.Collections.ObjectModel;
using System.Windows.Media;
using ColorPickerUI.Controls;
using ColorPickerUI.Enums;
var picker = new ColorPicker();
picker.Palette = ColorPaletteType.Custom;
picker.PresetCustomColors = new ObservableCollection<Color>
{
    Colors.Red,
    Colors.Orange,
    Colors.Yellow,
    Colors.Green,
    Colors.Blue,
    Colors.Purple
};
```
---
## Демонстрационное приложение
В репозитории находится демонстрационное WPF-приложение, показывающее использование и настройку элемента ColorPicker, включая переключение тем и локализацию.

## Лицензия

Проект распространяется под лицензией [MIT License](LICENSE).


