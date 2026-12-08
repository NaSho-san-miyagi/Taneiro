using System.Windows;
using System.Windows.Media;

namespace Taneiro.App.Helpers;

/// <summary>
/// サイドバー項目用の添付プロパティ。
/// </summary>
public static class SidebarProperties
{
    public static readonly DependencyProperty IconProperty =
        DependencyProperty.RegisterAttached(
            "Icon",
            typeof(Geometry),
            typeof(SidebarProperties),
            new PropertyMetadata(null));

    public static Geometry? GetIcon(DependencyObject obj) => (Geometry?)obj.GetValue(IconProperty);
    public static void SetIcon(DependencyObject obj, Geometry? value) => obj.SetValue(IconProperty, value);

    public static readonly DependencyProperty IsSelectedProperty =
        DependencyProperty.RegisterAttached(
            "IsSelected",
            typeof(bool),
            typeof(SidebarProperties),
            new PropertyMetadata(false));

    public static bool GetIsSelected(DependencyObject obj) => (bool)obj.GetValue(IsSelectedProperty);
    public static void SetIsSelected(DependencyObject obj, bool value) => obj.SetValue(IsSelectedProperty, value);

    public static readonly DependencyProperty IsCollapsedProperty =
        DependencyProperty.RegisterAttached(
            "IsCollapsed",
            typeof(bool),
            typeof(SidebarProperties),
            new PropertyMetadata(false));

    public static bool GetIsCollapsed(DependencyObject obj) => (bool)obj.GetValue(IsCollapsedProperty);
    public static void SetIsCollapsed(DependencyObject obj, bool value) => obj.SetValue(IsCollapsedProperty, value);
}

