using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Layouts;
using Shitalka.Models;
using Shitalka.Pages;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace Shitalka.Controls
{
    public class LiquidGlassTabBar : Grid
    {
        private readonly AbsoluteLayout _indicatorContainer;
        private readonly BoxView _glassBackground;
        private readonly Grid _buttonsGrid;
        private readonly ObservableCollection<LiquidTabItem> _items;
        private readonly Dictionary<Grid, TabButtonElements> _buttonElements = new();

        private const double BarHeight = 72;
        private const double CornerRadiusValue = 35;
        private const uint AnimationDuration = 300;
        private Easing _animationEasing = Easing.CubicOut;

        private static readonly Color ActiveColor = Color.FromArgb("#FF4081");
        private static readonly Color InactiveColor = Color.FromArgb("#6B7280");
        private static readonly Color CapsuleColor = Color.FromArgb("#FFF0F4F8");
        private new static readonly Color BackgroundColor = Color.FromArgb("#FFFFFF");

        public static readonly BindableProperty ItemsProperty =
            BindableProperty.Create(nameof(Items), typeof(ObservableCollection<LiquidTabItem>), typeof(LiquidGlassTabBar), null, propertyChanged: OnItemsChanged);

        public static readonly BindableProperty SelectedIndexProperty =
            BindableProperty.Create(nameof(SelectedIndex), typeof(int), typeof(LiquidGlassTabBar), -1, BindingMode.TwoWay, propertyChanged: OnSelectedIndexChanged);

        public static readonly BindableProperty PageContainerProperty =
            BindableProperty.Create(nameof(PageContainer), typeof(Grid), typeof(LiquidGlassTabBar), null);

        public static readonly BindableProperty MainPageReferenceProperty =
            BindableProperty.Create(nameof(MainPageReference), typeof(MainPage), typeof(LiquidGlassTabBar), null);

        public ObservableCollection<LiquidTabItem> Items
        {
            get => _items;
            set => SetValue(ItemsProperty, value);
        }

        public int SelectedIndex
        {
            get => (int)GetValue(SelectedIndexProperty);
            set => SetValue(SelectedIndexProperty, value);
        }

        public Grid? PageContainer
        {
            get => (Grid?)GetValue(PageContainerProperty);
            set => SetValue(PageContainerProperty, value);
        }

        public MainPage? MainPageReference
        {
            get => (MainPage?)GetValue(MainPageReferenceProperty);
            set => SetValue(MainPageReferenceProperty, value);
        }

        public event EventHandler<int>? TabSelected;

        public LiquidGlassTabBar()
        {
            _items = new ObservableCollection<LiquidTabItem>();

            this.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            this.Padding = new Thickness(12, 8, 12, 12);

            var mainContainer = new Grid
            {
                HeightRequest = BarHeight,
                VerticalOptions = LayoutOptions.End
            };

            // 1. Фон бара
            _glassBackground = new BoxView
            {
                Background = new SolidColorBrush(BackgroundColor),
                CornerRadius = CornerRadiusValue,
                Shadow = new Shadow
                {
                    Brush = new SolidColorBrush(Colors.Black),
                    Offset = new Point(0, 4),
                    Radius = 15,
                    Opacity = 0.08f
                },
                HorizontalOptions = LayoutOptions.Fill,
                VerticalOptions = LayoutOptions.Fill
            };

            // 2. Обводка бара
            var border = new Border
            {
                Stroke = new SolidColorBrush(Color.FromArgb("#D1D5DB")),
                StrokeThickness = 1.5,
                StrokeShape = new RoundRectangle { CornerRadius = CornerRadiusValue },
                BackgroundColor = Colors.Transparent,
                HorizontalOptions = LayoutOptions.Fill,
                VerticalOptions = LayoutOptions.Fill
            };

            // 3. Сетка для кнопок
            _buttonsGrid = new Grid { ColumnSpacing = 0 };

            // 4. Контейнер для капсулы
            _indicatorContainer = new AbsoluteLayout
            {
                BackgroundColor = Colors.Transparent,
                HorizontalOptions = LayoutOptions.Fill,
                VerticalOptions = LayoutOptions.Fill,
                ZIndex = 0
            };

            // Сама капсула (закругление как у бара)
            var indicator = new BoxView
            {
                Background = new SolidColorBrush(CapsuleColor),
                CornerRadius = 30, // Почти как у бара (35)
                Shadow = new Shadow
                {
                    Brush = new SolidColorBrush(Color.FromArgb("#80FF4081")),
                    Offset = new Point(0, 0),
                    Radius = 6,
                    Opacity = 0.3f
                }
            };
            _indicatorContainer.Children.Add(indicator);

            // 5. Верхний блик
            var highlight = new BoxView
            {
                Background = new LinearGradientBrush(
                    new GradientStopCollection
                    {
                        new GradientStop(Color.FromRgba(255, 255, 255, 0.8), 0.0f),
                        new GradientStop(Color.FromRgba(255, 255, 255, 0.0), 1.0f)
                    },
                    new Point(0, 0), new Point(0, 1)),
                CornerRadius = CornerRadiusValue,
                HeightRequest = BarHeight / 2,
                VerticalOptions = LayoutOptions.Start,
                Opacity = 0.6
            };

            // Сборка слоёв
            mainContainer.Children.Add(_glassBackground);
            mainContainer.Children.Add(border);
            mainContainer.Children.Add(_indicatorContainer);
            mainContainer.Children.Add(highlight);
            mainContainer.Children.Add(_buttonsGrid);

            this.Children.Add(mainContainer);

            this.SizeChanged += (s, e) => UpdateIndicatorPosition();
        }

        private static void OnItemsChanged(BindableObject bindable, object? oldValue, object? newValue)
        {
            if (bindable is LiquidGlassTabBar bar && newValue is ObservableCollection<LiquidTabItem> items)
            {
                bar._buttonsGrid.ColumnDefinitions.Clear();
                bar._buttonsGrid.Children.Clear();
                bar._buttonElements.Clear();

                foreach (var item in items)
                {
                    bar._buttonsGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });

                    int index = items.IndexOf(item);

                    string glyph = index switch
                    {
                        0 => "\uf015",
                        1 => "\uf555",
                        2 => "\uf0fe",
                        3 => "\uf02e",
                        4 => "\uf007",
                        _ => "\uf015"
                    };

                    string title = index switch
                    {
                        0 => "Главная",
                        1 => "Финансы",
                        2 => "Добавить",
                        3 => "Сохранено",
                        4 => "Профиль",
                        _ => "Tab"
                    };

                    // Иконка
                    var iconImage = new Image
                    {
                        Source = new FontImageSource
                        {
                            Glyph = glyph,
                            FontFamily = "FontAwesome",
                            Size = 22,
                            Color = InactiveColor
                        },
                        HeightRequest = 24,
                        WidthRequest = 24,
                        HorizontalOptions = LayoutOptions.Center,
                        VerticalOptions = LayoutOptions.Center
                    };

                    // Текст
                    var label = new Label
                    {
                        Text = title,
                        TextColor = InactiveColor,
                        FontSize = 12,
                        FontAttributes = FontAttributes.None,
                        HorizontalOptions = LayoutOptions.Center,
                        VerticalOptions = LayoutOptions.Center,
                        Margin = new Thickness(0, 0, 0, 0),
                        Opacity = 1.0
                    };

                    // Контейнер кнопки (центровка по вертикали)
                    var btnGrid = new Grid
                    {
                        RowDefinitions = new RowDefinitionCollection
                        {
                            new RowDefinition(GridLength.Star),
                            new RowDefinition(GridLength.Auto)
                        },
                        BackgroundColor = Colors.Transparent,
                        Padding = new Thickness(0, 0, 0, 0),
                        ColumnSpacing = 0,
                        RowSpacing = 2,
                        VerticalOptions = LayoutOptions.Center
                    };

                    Grid.SetRow(iconImage, 0);
                    Grid.SetRow(label, 1);

                    btnGrid.Children.Add(iconImage);
                    btnGrid.Children.Add(label);

                    var tapGesture = new TapGestureRecognizer();
                    tapGesture.Tapped += bar.OnTabClicked;
                    btnGrid.GestureRecognizers.Add(tapGesture);

                    bar._buttonElements[btnGrid] = new TabButtonElements { Icon = iconImage, Label = label };

                    bar._buttonsGrid.Children.Add(btnGrid);
                    Grid.SetColumn(btnGrid, index);
                }

                if (bar.SelectedIndex == -1 && items.Count > 0)
                    bar.SelectedIndex = 0;
            }
        }

        private static void OnSelectedIndexChanged(BindableObject bindable, object? oldValue, object? newValue)
        {
            if (bindable is LiquidGlassTabBar bar)
            {
                bar.UpdateVisualStates();
                bar.UpdateIndicatorPosition();
                bar.TabSelected?.Invoke(bar, bar.SelectedIndex);
                bar.SwitchPage(bar.SelectedIndex);
            }
        }

        private void OnTabClicked(object? sender, EventArgs e)
        {
            if (sender is Grid btnGrid)
            {
                int index = Grid.GetColumn(btnGrid);
                if (index != SelectedIndex)
                {
                    SelectedIndex = index;
                }
            }
        }

        private void UpdateVisualStates()
        {
            for (int i = 0; i < _buttonsGrid.Children.Count; i++)
            {
                if (_buttonsGrid.Children[i] is Grid btnGrid && _buttonElements.TryGetValue(btnGrid, out var elements))
                {
                    var isActive = i == SelectedIndex;

                    if (elements.Icon != null)
                    {
                        var source = (FontImageSource)elements.Icon.Source;
                        source.Color = isActive ? ActiveColor : InactiveColor;
                        _ = elements.Icon.ScaleToAsync(isActive ? 1.1 : 1.0, AnimationDuration, _animationEasing);
                    }

                    if (elements.Label != null)
                    {
                        elements.Label.TextColor = isActive ? ActiveColor : InactiveColor;
                        elements.Label.FontAttributes = isActive ? FontAttributes.Bold : FontAttributes.None;
                        elements.Label.Opacity = isActive ? 1.0 : 0.7;
                    }
                }
            }
        }

        private void UpdateIndicatorPosition()
        {
            if (SelectedIndex < 0 || SelectedIndex >= _buttonsGrid.ColumnDefinitions.Count) return;

            var columnWidth = _buttonsGrid.Width / _buttonsGrid.ColumnDefinitions.Count;
            var targetWidth = columnWidth * 0.75;
            var targetX = (SelectedIndex * columnWidth) + ((columnWidth - targetWidth) / 2);
            var targetHeight = BarHeight - 16;
            var targetY = 8;

            var indicatorBox = _indicatorContainer.Children[0] as BoxView;
            if (indicatorBox == null) return;

            MainThread.BeginInvokeOnMainThread(() =>
            {
                AbsoluteLayout.SetLayoutBounds(indicatorBox, new Rect(targetX, targetY, targetWidth, targetHeight));
                AbsoluteLayout.SetLayoutFlags(indicatorBox, AbsoluteLayoutFlags.None);
                _ = AnimateIndicatorAsync(indicatorBox);
            });
        }

        private async Task AnimateIndicatorAsync(BoxView indicator)
        {
            await indicator.FadeToAsync(0.5, 100);
            await indicator.FadeToAsync(1, 200, _animationEasing);
        }

        private void SwitchPage(int index)
        {
            if (PageContainer == null) return;

            PageContainer.Children.Clear();

            if (index == 0)
            {
                if (MainPageReference != null)
                {
                    MainPageReference.MainContentGrid.IsVisible = true;
                }
                return;
            }

            if (MainPageReference != null)
            {
                MainPageReference.MainContentGrid.IsVisible = false;
            }

            ContentView? newPage = index switch
            {
                1 => new FinancePage(),
                2 => new AddPage(),
                3 => new SavedPage(),
                4 => new ProfilePage(),
                _ => null
            };

            if (newPage != null)
            {
                newPage.BackgroundColor = Color.FromArgb("#F5F5F7");
                PageContainer.Children.Add(newPage);
            }
        }

        private class TabButtonElements
        {
            public Image? Icon { get; set; }
            public Label? Label { get; set; }
        }
    }
}