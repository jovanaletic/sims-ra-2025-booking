using System;
using System.Windows;
using System.Windows.Controls;

namespace BookingApp.WPF.Utils
{
    public static class TooltipManager
    {
        private static bool _tooltipsEnabled = false;

        public static bool TooltipsEnabled
        {
            get => _tooltipsEnabled;
            set
            {
                _tooltipsEnabled = value;
                TooltipsEnabledChanged?.Invoke(value);
            }
        }

        public static event Action<bool> TooltipsEnabledChanged;

        public static void ToggleTooltips()
        {
            TooltipsEnabled = !TooltipsEnabled;
        }

        public static void SetTooltipIfEnabled(FrameworkElement element, string tooltipText)
        {
            if (TooltipsEnabled)
            {
                element.ToolTip = tooltipText;
            }
            else
            {
                element.ToolTip = null;
            }
        }

        public static void UpdateAllTooltips(DependencyObject parent)
        {
            if (parent == null) return;

            for (int i = 0; i < System.Windows.Media.VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                var child = System.Windows.Media.VisualTreeHelper.GetChild(parent, i);

                if (child is FrameworkElement element)
                {
                    var tooltipText = GetTooltipText(element);
                    if (!string.IsNullOrEmpty(tooltipText))
                    {
                        SetTooltipIfEnabled(element, tooltipText);
                    }
                }

                UpdateAllTooltips(child);
            }
        }

        private static string GetTooltipText(FrameworkElement element)
        {
            return GetTooltipTextProperty(element);
        }

        // Attached property za čuvanje teksta tooltip-a
        public static readonly DependencyProperty TooltipTextProperty =
            DependencyProperty.RegisterAttached(
                "TooltipText",
                typeof(string),
                typeof(TooltipManager),
                new PropertyMetadata(null, OnTooltipTextChanged));

        public static void SetTooltipText(DependencyObject element, string value)
        {
            element.SetValue(TooltipTextProperty, value);
        }

        public static string GetTooltipTextProperty(DependencyObject element)
        {
            return (string)element.GetValue(TooltipTextProperty);
        }

        private static void OnTooltipTextChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is FrameworkElement element && e.NewValue is string tooltipText)
            {
                SetTooltipIfEnabled(element, tooltipText);
            }
        }
    }
}