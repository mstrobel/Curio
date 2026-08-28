using System.Windows.Input;

using Curio.Wire;
using Cursorial.UI;

namespace Curio.Commandlets;

/// <summary>`curio input` — a single-line text prompt.</summary>
public sealed class InputViewModel : CommandletViewModel
{
    public InputViewModel(UIApplication app, string prompt, string initialValue, bool required, string placeholder = "") : base(app)
    {
        Prompt = prompt;
        Placeholder = placeholder;
        Text = initialValue;
        Required = required;
        AcceptCommand = new DelegateCommand(Accept);
    }

    public string Prompt { get; init => SetProperty(ref field, value); }

    public string Text
    {
        get;
        set
        {
            SetProperty(ref field, value);
            (AcceptCommand as IRequeryCommand)?.RaiseCanExecuteChanged();
        }
    }

    public bool Required { get; init => SetProperty(ref field, true); }

    public bool IsRequiredIndicatorVisible { get; private set => SetProperty(ref field, value); }

    public string Placeholder { get; init => SetProperty(ref field, value); }

    public ICommand AcceptCommand { get; init => SetProperty(ref field, value); }

    protected override void Accept()
    {
        if (Required && string.IsNullOrWhiteSpace(Text))
        {
            IsRequiredIndicatorVisible = true;
            return;
        }
        base.Accept();
    }

    public override Variable BuildResult(string name)
        => new(name, VariableKind.Text, [Text], []);
}
