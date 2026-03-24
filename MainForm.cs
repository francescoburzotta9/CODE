using System;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace MAG;

public sealed class MainForm : Form
{
    private readonly TextBox _contentTextBox;
    private readonly Label _pathLabel;
    private readonly Label _iconPathLabel;
    private readonly Label _backupPathLabel;
    private readonly string _localStorageFile;
    private readonly string _settingsFile;
    private readonly string _backupFolder;

    public MainForm()
    {
        Text = "MAG";
        StartPosition = FormStartPosition.CenterScreen;
        Width = 950;
        Height = 670;

        _localStorageFile = ResolveStoragePath("mag-data.txt");
        _settingsFile = ResolveStoragePath("mag-settings.txt");
        _backupFolder = ResolveBackupFolder();

        var titleLabel = new Label
        {
            Text = "MAG - Salvataggio locale",
            AutoSize = true,
            Font = new Font("Segoe UI", 14, FontStyle.Bold),
            Location = new Point(20, 16)
        };

        _pathLabel = new Label
        {
            Text = $"Percorso dati: {_localStorageFile}",
            AutoSize = false,
            Width = 900,
            Height = 24,
            Location = new Point(20, 48)
        };

        _iconPathLabel = new Label
        {
            Text = "Icona: predefinita",
            AutoSize = false,
            Width = 900,
            Height = 24,
            Location = new Point(20, 72)
        };

        _backupPathLabel = new Label
        {
            Text = $"Backup: {_backupFolder}",
            AutoSize = false,
            Width = 900,
            Height = 24,
            Location = new Point(20, 96)
        };

        _contentTextBox = new TextBox
        {
            Multiline = true,
            ScrollBars = ScrollBars.Vertical,
            Width = 900,
            Height = 430,
            Location = new Point(20, 126),
            Font = new Font("Segoe UI", 10)
        };

        var saveButton = new Button
        {
            Text = "Salva in locale",
            Width = 130,
            Height = 36,
            Location = new Point(20, 570)
        };
        saveButton.Click += (_, _) => SaveLocally();

        var loadButton = new Button
        {
            Text = "Carica locale",
            Width = 130,
            Height = 36,
            Location = new Point(160, 570)
        };
        loadButton.Click += (_, _) => LoadLocalContent();

        var downloadButton = new Button
        {
            Text = "Crea download",
            Width = 130,
            Height = 36,
            Location = new Point(300, 570)
        };
        downloadButton.Click += (_, _) => ExportToDownloadFile();

        var iconButton = new Button
        {
            Text = "Inserisci .ico",
            Width = 130,
            Height = 36,
            Location = new Point(440, 570)
        };
        iconButton.Click += (_, _) => SelectIconFile();

        var backupButton = new Button
        {
            Text = "Crea backup",
            Width = 130,
            Height = 36,
            Location = new Point(580, 570)
        };
        backupButton.Click += (_, _) => CreateBackupCopy();

        Controls.Add(titleLabel);
        Controls.Add(_pathLabel);
        Controls.Add(_iconPathLabel);
        Controls.Add(_backupPathLabel);
        Controls.Add(_contentTextBox);
        Controls.Add(saveButton);
        Controls.Add(loadButton);
        Controls.Add(downloadButton);
        Controls.Add(iconButton);
        Controls.Add(backupButton);

        LoadLocalContent();
        LoadSavedIcon();
    }

    private static string ResolveStoragePath(string fileName)
    {
        var programFilesX86 = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);
        var preferredFolder = Path.Combine(programFilesX86, "MAG");

        try
        {
            Directory.CreateDirectory(preferredFolder);
            return Path.Combine(preferredFolder, fileName);
        }
        catch
        {
            var fallback = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "MAG");
            Directory.CreateDirectory(fallback);
            return Path.Combine(fallback, fileName);
        }
    }

    private static string ResolveBackupFolder()
    {
        var programFilesX86 = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);
        var preferredBackup = Path.Combine(programFilesX86, "MAG", "backup");

        try
        {
            Directory.CreateDirectory(preferredBackup);
            return preferredBackup;
        }
        catch
        {
            var fallbackBackup = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "MAG",
                "backup");
            Directory.CreateDirectory(fallbackBackup);
            return fallbackBackup;
        }
    }

    private void LoadLocalContent()
    {
        if (File.Exists(_localStorageFile))
        {
            _contentTextBox.Text = File.ReadAllText(_localStorageFile, Encoding.UTF8);
            return;
        }

        _contentTextBox.Text = "Incolla qui il codice/allegato da salvare in locale.";
    }

    private void SaveLocally()
    {
        File.WriteAllText(_localStorageFile, _contentTextBox.Text, Encoding.UTF8);
        CreateBackupCopy(silent: true);

        MessageBox.Show(
            $"Contenuto salvato con successo in:\n{_localStorageFile}",
            "MAG",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    private void CreateBackupCopy(bool silent = false)
    {
        try
        {
            Directory.CreateDirectory(_backupFolder);
            var backupFileName = $"mag-backup-{DateTime.Now:yyyyMMdd-HHmmss}.txt";
            var backupFile = Path.Combine(_backupFolder, backupFileName);
            File.WriteAllText(backupFile, _contentTextBox.Text, Encoding.UTF8);

            if (!silent)
            {
                MessageBox.Show(
                    $"Backup creato in:\n{backupFile}",
                    "MAG",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }
        catch (Exception ex)
        {
            if (!silent)
            {
                MessageBox.Show(
                    $"Errore durante il backup:\n{ex.Message}",
                    "MAG",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }

    private void ExportToDownloadFile()
    {
        using var dialog = new SaveFileDialog
        {
            Filter = "Text file (*.txt)|*.txt|All files (*.*)|*.*",
            FileName = "MAG-download.txt",
            Title = "Scegli dove salvare il file di download"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        File.WriteAllText(dialog.FileName, _contentTextBox.Text, Encoding.UTF8);
        MessageBox.Show(
            $"File di download creato in:\n{dialog.FileName}",
            "MAG",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    private void SelectIconFile()
    {
        using var dialog = new OpenFileDialog
        {
            Filter = "Icona Windows (*.ico)|*.ico",
            Title = "Seleziona il file .ico da usare nell'app"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        TryApplyIcon(dialog.FileName, showSuccessMessage: true);
    }

    private void LoadSavedIcon()
    {
        if (!File.Exists(_settingsFile))
        {
            return;
        }

        var iconPath = File.ReadAllText(_settingsFile, Encoding.UTF8).Trim();
        if (string.IsNullOrWhiteSpace(iconPath) || !File.Exists(iconPath))
        {
            return;
        }

        TryApplyIcon(iconPath, showSuccessMessage: false);
    }

    private void TryApplyIcon(string iconPath, bool showSuccessMessage)
    {
        try
        {
            using var iconStream = File.OpenRead(iconPath);
            Icon = new Icon(iconStream);
            File.WriteAllText(_settingsFile, iconPath, Encoding.UTF8);
            _iconPathLabel.Text = $"Icona: {iconPath}";

            if (showSuccessMessage)
            {
                MessageBox.Show(
                    "Icona applicata e salvata.",
                    "MAG",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Impossibile caricare l'icona selezionata.\nDettaglio: {ex.Message}",
                "MAG",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
