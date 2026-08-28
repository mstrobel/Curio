using Curio.Commandlets;
using Cursorial.UI;
using Cursorial.UI.Controls;

namespace Curio.Views;

public partial class ChooseView
{
    public ChooseView() => InitializeComponent();

    protected override void OnAttachedToTree(in TreeAttachmentEventArgs e)
    {
        base.OnAttachedToTree(e);
        List.Focus(); // arrows/Enter route from the list without a click-first
    }

    private void OnItemActivated(object? sender, ItemActivatedEventArgs e)
    {
        if (e.Item is string item && DataContext is ChooseViewModel vm)
        {
            vm.Selected = item;
            vm.AcceptCommand.Execute(null);
        }
    }
}
