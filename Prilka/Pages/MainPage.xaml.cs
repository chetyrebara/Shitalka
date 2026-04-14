using Shitalka.Models;
using System.Collections.ObjectModel;

namespace Shitalka;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        InitializeTabs();
    }

    // Добавь это свойство:
    public Grid MainContentGrid => MainContent;

    private void InitializeTabs()
    {
        var tabs = new ObservableCollection<LiquidTabItem>
        {
            new LiquidTabItem(),
            new LiquidTabItem(),
            new LiquidTabItem(),
            new LiquidTabItem(),
            new LiquidTabItem()
        };

        MyTabBar.Items = tabs;
        MyTabBar.SelectedIndex = 0;
        MyTabBar.PageContainer = PageContainer;
        MyTabBar.MainPageReference = this;
    }
}