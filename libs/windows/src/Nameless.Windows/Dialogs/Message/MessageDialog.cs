using Nameless.Contracts;
using Nameless.Helpers;
using Nameless.Windows.Localization;

namespace Nameless.Windows.Dialogs.Message;

/// <summary>
///     Message Dialog
/// </summary>
public class MessageDialog : IMessageDialog {
    private readonly ITranslator<MessageDialog> _translator;

    /// <summary>
    ///     Initializes a new instance of <see cref="MessageDialog"/> class.
    /// </summary>
    /// <param name="translator">
    ///     The translator.
    /// </param>
    public MessageDialog(ITranslator<MessageDialog> translator) {
        _translator = Throws.When.Null(translator);
    }

    /// <inheritdoc/>
    public MessageDialogResult Show(string message, Action<MessageDialogOptions> configure) {
        var options = ActionHelper.FromDelegate(configure);
        var title = options.Title ?? _translator["Show_FallbackTitle"];
        var button = options.Buttons.ToSystem();
        var icon = options.Icon.ToSystem();

        var result = options.Owner is null
            ? SysMessageBox.Show(message, title, button, icon)
            : SysMessageBox.Show(options.Owner, message, title, button, icon);

        return result.ToMessageDialogResult();
    }
}