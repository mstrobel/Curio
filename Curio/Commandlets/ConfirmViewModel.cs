using System.Windows.Input;

using Curio.Wire;
using Cursorial.UI;

namespace Curio.Commandlets;

/// <summary>
/// `curio confirm` — a yes/no question. "Yes" accepts (exit 0, receipt retained); "No" exits with the
/// canceled code and clears, per the gum-parity convention (§4.4 of the design doc; `--optional` binding of
/// a false result arrives with the M1 runner semantics).
/// </summary>
public sealed class ConfirmViewModel : CommandletViewModel
{
    public const string DefaultYesPrompt = "[fg Theme.MutedBrush]\\[[/][fg Theme.SuccessBrush]Y[/][fg Theme.MutedBrush]" +
                                           "/[/][fg Theme.DangerBrush]n[/][fg Theme.MutedBrush]][/]";

    public const string DefaultNoPrompt = "[fg Theme.MutedBrush]\\[[/][fg Theme.DangerBrush]y[/][fg Theme.MutedBrush]" +
                                           "/[/][fg Theme.SuccessBrush]N[/][fg Theme.MutedBrush]][/]";

    public ConfirmViewModel(UIApplication app, string message, bool defaultResponse = false) : base(app)
    {
        Message = message;
        YesCommand = new DelegateCommand(Accept);
        NoCommand = new DelegateCommand(Cancel);
        DefaultCommand = defaultResponse ? YesCommand : NoCommand;
    }

    private void UpdatePrompt()
        => Prompt = ReferenceEquals(DefaultCommand, YesCommand) ? DefaultYesPrompt : DefaultNoPrompt;

    public string Prompt { get; private set => SetProperty(ref field, value); } = null!;

    public string Message { get; init => SetProperty(ref field, value); }

    public ICommand YesCommand { get; init => SetProperty(ref field, value); }

    public ICommand NoCommand { get; init => SetProperty(ref field, value); }

    public ICommand DefaultCommand
    {
        get;
        init
        {
            SetProperty(ref field, value);
            UpdatePrompt();
        }
    }

    public override Variable BuildResult(string name)
        => new(name, VariableKind.Bool, ["true"], []);
}
