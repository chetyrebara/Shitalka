using System;
using System.Collections.Generic;
using System.Text;

namespace Shitalka.Models
{
    public class LiquidTabItem
    {
        // Название вкладки (можно использовать для всплывающих подсказок)
        public string Title { get; set; } = "";

        // Символ иконки. Пока оставим пустым, позже настроим шрифт.
        public string IconGlyph { get; set; } = "";

        // Цвет активной иконки
        public Color ActiveColor { get; set; } = Colors.White;

        // Цвет неактивной иконки
        public Color InactiveColor { get; set; } = Colors.Gray;

        // Флаг состояния (внутренний)
        public bool IsSelected { get; set; }
    }
}
