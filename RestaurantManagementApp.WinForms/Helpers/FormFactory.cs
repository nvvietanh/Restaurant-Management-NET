using Microsoft.Extensions.DependencyInjection;

namespace RestaurantManagementApp.WinForms.Helpers;

/// <summary>
/// Factory class for creating forms with dependency injection
/// </summary>
public static class FormFactory
{
    /// <summary>
    /// Create a form instance with dependency injection
    /// </summary>
    public static T Create<T>() where T : Form
    {
        return Program.GetService<T>();
    }

    /// <summary>
    /// Create a form instance without DI (for simple forms)
    /// </summary>
    public static T CreateSimple<T>() where T : Form, new()
    {
        return new T();
    }

    /// <summary>
    /// Show a form as dialog
    /// </summary>
    public static DialogResult ShowDialog<T>() where T : Form
    {
        using var form = Create<T>();
        return form.ShowDialog();
    }

    /// <summary>
    /// Show a form as dialog with parent
    /// </summary>
    public static DialogResult ShowDialog<T>(IWin32Window owner) where T : Form
    {
        using var form = Create<T>();
        return form.ShowDialog(owner);
    }

    /// <summary>
    /// Show a form (non-modal)
    /// </summary>
    public static void Show<T>() where T : Form
    {
        var form = Create<T>();
        form.Show();
    }

    /// <summary>
    /// Show a form with parent (non-modal)
    /// </summary>
    public static void Show<T>(IWin32Window owner) where T : Form
    {
        var form = Create<T>();
        form.Show(owner);
    }
}
