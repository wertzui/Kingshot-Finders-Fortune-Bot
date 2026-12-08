using System.Drawing;

namespace KingshotFindersFortuneBot;

/// <summary>Asks the user for the game mode of a map whose file name does not contain it.</summary>
internal sealed class GameModeDialog : Form
{
    private readonly ComboBox _modeBox = new() { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill };

    public GameModeDialog(string mapName)
    {
        Text = "Game mode";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Icon = AppIcon.Instance;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;

        var okButton = new Button { Text = "OK", AutoSize = true, DialogResult = DialogResult.OK };
        var cancelButton = new Button { Text = "Cancel", AutoSize = true, DialogResult = DialogResult.Cancel };
        foreach (var mode in GameMode.All)
            _modeBox.Items.Add(mode);
        _modeBox.SelectedIndex = 0;

        var buttons = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.RightToLeft, Dock = DockStyle.Fill };
        buttons.Controls.Add(cancelButton);
        buttons.Controls.Add(okButton);

        var root = new TableLayoutPanel { AutoSize = true, ColumnCount = 1, RowCount = 3, Padding = new Padding(12) };
        root.Controls.Add(new Label
        {
            AutoSize = true,
            MaximumSize = new Size(DeviceDpi * 4, 0),
            Margin = new Padding(0, 0, 0, 8),
            Text = $"The file name of '{mapName}' does not tell the game mode. Which game mode is the map for?",
        }, 0, 0);
        root.Controls.Add(_modeBox, 0, 1);
        root.Controls.Add(buttons, 0, 2);
        Controls.Add(root);

        AcceptButton = okButton;
        CancelButton = cancelButton;
    }

    public GameMode SelectedMode => (GameMode)_modeBox.SelectedItem!;
}
