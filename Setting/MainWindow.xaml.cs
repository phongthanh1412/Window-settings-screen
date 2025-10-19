using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;

namespace Setting
{
    public sealed partial class MainWindow : Window
    {
        private const double SidebarWidth = 300;
        private const double MinBreakpointWidth = 1050;
        private const double MinSidebarHideWidth = 700;
        private const double MaxPadding = 300;
        private const double MaxTextBoxWidth = 500;
        private const double MinTextBoxWidth = 200;
        private const double MaxHeaderFontSize = 12;
        private const double MinHeaderFontSize = 10;
        private const double MaxIconFontSize = 12;
        private const double MinIconFontSize = 8;

        private Grid? cardsGrid;
        private Border? homeBorder;
        private ScrollViewer? scrollViewer;
        private TextBox? searchTextBox;
        private Grid? headerGrid;
        private TextBlock? headerTextBlock;
        private FontIcon? menuIcon;
        private FontIcon? headerFontIcon;
        private StackPanel? sidebarStackPanel;
        private Grid? mainGrid;
        private ColumnDefinition? sidebarColumn;

        public MainWindow()
        {
            InitializeComponent();
            Activated += MainWindow_Activated;
            SizeChanged += MainWindow_SizeChanged;
        }
        private void MainWindow_Activated(object sender, WindowActivatedEventArgs args)
        {
            if (args.WindowActivationState == WindowActivationState.Deactivated)
                return;

            // Find all UI elements once on activation
            var rootGrid = (Grid)Content;
            mainGrid = (Grid)rootGrid.Children[1];

            if (mainGrid != null)
            {
                scrollViewer = (ScrollViewer)mainGrid.Children[1];
                var stackPanel = scrollViewer?.Content as StackPanel;
                if (stackPanel != null)
                {
                    homeBorder = stackPanel.Children[0] as Border;
                    cardsGrid = stackPanel.Children[1] as Grid;
                }

                headerGrid = (Grid)rootGrid.Children[0];

                // Left section: icon + "Settings"
                var leftStackPanel = (StackPanel)headerGrid.Children[0];
                headerFontIcon = (FontIcon)leftStackPanel.Children[0];
                headerTextBlock = (TextBlock)leftStackPanel.Children[1];

                // Center section: search grid
                var searchGrid = (Grid)headerGrid.Children[1];
                menuIcon = (FontIcon)searchGrid.Children[0]; 
                searchTextBox = (TextBox)searchGrid.Children[2];

                // Sidebar and column
                sidebarStackPanel = (StackPanel)mainGrid.Children[0];
                sidebarColumn = mainGrid.ColumnDefinitions[0];
            }

            // Center the search box initially
            if (searchTextBox != null)
            {
                searchTextBox.HorizontalAlignment = HorizontalAlignment.Center;
                searchTextBox.VerticalAlignment = VerticalAlignment.Center;
            }

            if (IsLayoutReady())
                UpdateLayoutBasedOnSize(((Window)sender).Bounds.Width);
        }

        private void MainWindow_SizeChanged(object sender, WindowSizeChangedEventArgs args)
        {
            if (IsLayoutReady())
                UpdateLayoutBasedOnSize(args.Size.Width);
        }

        // Update everything when size changes
        private void UpdateLayoutBasedOnSize(double width)
        {
            if (!IsLayoutReady())
                return;

            double availableWidth = width - (sidebarStackPanel!.Visibility == Visibility.Visible ? SidebarWidth : 0);

            AdjustPaddingAndSearchBox(width, availableWidth);
            AdjustHeader(width, availableWidth);
            AdjustSidebarAndCardsLayout(width, availableWidth);

        }

        // Adjust padding and search box width
        private void AdjustPaddingAndSearchBox(double width, double availableWidth)
        {
            double basePadding = width * 0.2;
            double newLeftPadding = Math.Max(20, basePadding * (availableWidth / (width * 1.5)));
            double newRightPadding = Math.Max(20, basePadding * (availableWidth / (width * 1.5)));
            scrollViewer!.Padding = new Thickness(newLeftPadding, 0, newRightPadding, 5);

            double iconOffset = 40;
            double newTextBoxWidth = Math.Max(
                MinTextBoxWidth,
                Math.Min(MaxTextBoxWidth, (availableWidth - iconOffset) * (availableWidth / (width * 1.5)))
            );

            searchTextBox!.Width = newTextBoxWidth;
        }

        // Adjust header (scaling only)
        private void AdjustHeader(double width, double availableWidth)
        {
            if (!IsLayoutReady())
                return;

            if (width < 700)
            {
                // Compact mode
                MenuIcon.Visibility = Visibility.Visible;
                LeftStackPanel.Orientation = Orientation.Horizontal;
                SearchGrid.HorizontalAlignment = HorizontalAlignment.Left;
                searchTextBox!.Width = double.NaN; 
                SearchGrid.Margin = new Thickness(5,0,0,0);
                menuIcon!.Margin = new Thickness(0, 0, 8, 0);
                headerFontIcon!.Margin = new Thickness(8, 0, 0, 0);
                headerTextBlock!.Margin = new Thickness(0, 0, 0, 0);
                headerTextBlock.FontSize = Math.Max(8, MinHeaderFontSize); 
                headerFontIcon.FontSize = Math.Max(6, MinIconFontSize); 
            }
            else
            {
                // Normal mode
                MenuIcon.Visibility = Visibility.Collapsed;
                LeftStackPanel.Orientation = Orientation.Horizontal;
                SearchGrid.HorizontalAlignment = HorizontalAlignment.Center;
                searchTextBox!.Width = 500;
                SearchGrid.Margin = new Thickness(120, 0, 0, 0);
                double scaleFactor = availableWidth / (width * 1.5);
                double newHeaderFontSize = Math.Max(MinHeaderFontSize, MaxHeaderFontSize * scaleFactor);
                double newIconFontSize = Math.Max(MinIconFontSize, MaxIconFontSize * scaleFactor);
                headerTextBlock!.FontSize = newHeaderFontSize;
                headerFontIcon!.FontSize = newIconFontSize;
                double newMargin = Math.Max(3, 5 * scaleFactor);
                headerFontIcon.Margin = new Thickness(newMargin, 0, newMargin / 2, 0);
                headerTextBlock.Margin = new Thickness(newMargin / 2, 0, newMargin, 0);
            }
        }

        // Sidebar + card layout adjustment
        private void AdjustSidebarAndCardsLayout(double width, double availableWidth)
        {
            double newLeftPadding = scrollViewer!.Padding.Left;
            double newRightPadding = scrollViewer.Padding.Right;

            if (width < MinSidebarHideWidth)
            {
                sidebarStackPanel!.Visibility = Visibility.Collapsed;
                sidebarColumn!.Width = new GridLength(12);
                scrollViewer.Padding = new Thickness(5, 0, 20, 5);
                RebuildCardsGrid(vertical: true);
            }
            else if (width < Math.Max(MinBreakpointWidth, SidebarWidth + (availableWidth / 2 - newRightPadding) * 0.95))
            {
                sidebarStackPanel!.Visibility = Visibility.Visible;
                sidebarColumn!.Width = new GridLength(SidebarWidth * 0.6);
                scrollViewer.Padding = new Thickness(newLeftPadding, 0, newRightPadding*0.2, 5);
                RebuildCardsGrid(vertical: true);
            }
            else
            {
                sidebarStackPanel!.Visibility = Visibility.Visible;
                sidebarColumn!.Width = new GridLength(SidebarWidth);
                scrollViewer.Padding = new Thickness(newLeftPadding, 0, newRightPadding, 5);
                RebuildCardsGrid(vertical: false);
            }
        }

        // Rebuild card layout dynamically
        private void RebuildCardsGrid(bool vertical)
        {
            if (cardsGrid == null) return;

            cardsGrid.ColumnDefinitions.Clear();
            cardsGrid.RowDefinitions.Clear();

            if (vertical)
            {
                for (int i = 0; i < 5; i++)
                    cardsGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

                for (int i = 0; i < cardsGrid.Children.Count; i++)
                {
                    Grid.SetRow((FrameworkElement)cardsGrid.Children[i], i);
                    Grid.SetColumn((FrameworkElement)cardsGrid.Children[i], 0);
                }
            }
            else
            {
                cardsGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                cardsGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                for (int i = 0; i < 3; i++)
                    cardsGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

                // Example layout restoration (5 cards)
                if (cardsGrid.Children.Count >= 5)
                {
                    Grid.SetRow((FrameworkElement)cardsGrid.Children[0], 0);
                    Grid.SetColumn((FrameworkElement)cardsGrid.Children[0], 0);
                    Grid.SetRow((FrameworkElement)cardsGrid.Children[1], 1);
                    Grid.SetColumn((FrameworkElement)cardsGrid.Children[1], 0);
                    Grid.SetRow((FrameworkElement)cardsGrid.Children[2], 0);
                    Grid.SetColumn((FrameworkElement)cardsGrid.Children[2], 1);
                    Grid.SetRow((FrameworkElement)cardsGrid.Children[3], 1);
                    Grid.SetColumn((FrameworkElement)cardsGrid.Children[3], 1);
                    Grid.SetRow((FrameworkElement)cardsGrid.Children[4], 2);
                    Grid.SetColumn((FrameworkElement)cardsGrid.Children[4], 1);
                }
            }
        }

        // Ensure layout references are ready
        private bool IsLayoutReady()
        {
            return cardsGrid != null && scrollViewer != null && searchTextBox != null &&
                   headerGrid != null && headerTextBlock != null && headerFontIcon != null &&
                   sidebarStackPanel != null && mainGrid != null && sidebarColumn != null;
        }
    }
}
