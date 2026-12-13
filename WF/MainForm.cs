using System.Collections.Frozen;
using System.Drawing.Imaging;
using Timer = System.Windows.Forms.Timer;

namespace NTDocuments.WF;

public partial class MainForm : Form
{
	FindAndReplaceForm findAndReplaceForm = new();
	OpenTemplateForm openTemplateForm = new();
	AboutCodificationForm aboutCodificationForm = new();
	Timer roundTimer = new();
	DateTime roundTimerStart = DateTime.MinValue;


	static readonly Font SS14DefaultFont = new Font("NotoSans", 12);
	static readonly Font SS14DefaultBoldFont = new Font("NotoSans", 12, FontStyle.Bold);
	static readonly Font SS14DefaultItalicFont = new Font("NotoSans", 12, FontStyle.Italic);
	static readonly Font SS14DefaultBoldItalicFont = new Font("NotoSans", 12, FontStyle.Bold | FontStyle.Italic);
	static readonly Font SS14Header1Font = new Font("NotoSans", 24f, FontStyle.Bold);
	static readonly Font SS14Header2Font = new Font("NotoSans", 16.97f, FontStyle.Bold);
	static readonly Font SS14Header3Font = new Font("NotoSans", 13.85f, FontStyle.Bold);
	static readonly Font SS14MonoFont = new Font("monospace", 12);

	static readonly IReadOnlyList<(Font font, string label)> SS14Fonts = [
		( SS14DefaultFont, "Обычный" ),
		( SS14MonoFont,    "Моно" ),
		( SS14Header3Font, "Заголовок 3" ),
		( SS14Header2Font, "Заголовок 2" ),
		( SS14Header1Font, "Заголовок 1" ),
	];

	public MainForm()
	{
		InitializeComponent();

		InitControls();

		createToolStripMenuItem.Click += (_, _) => CreateNewFile();
		findAndReplaceToolStripMenuItem.Click += (_, _) => OpenFindAndReplaceForm();

		copyToolStripMenuItem.Click += (_, _) => {
			richTextBox.Copy();
		};
		pasteToolStripMenuItem.Click += (_, _) => {
			richTextBox.Paste();
		};
		selectAllToolStripMenuItem.Click += (_, _) => {
			richTextBox.SelectAll();
		};
		undoToolStripMenuItem.Click += (_, _) => {
			richTextBox.Undo();
		};
		redoToolStripMenuItem.Click += (_, _) => {
			richTextBox.Redo();
		};
		cutToolStripMenuItem.Click += (_, _) => {
			richTextBox.Cut();
		};
		toggleBoldToolStripMenuItem.Click += (_, _) => {
			ToggleFontStyleAtSelected(FontStyle.Bold);
		};
		toggleItalicToolStripMenuItem.Click += (_, _) => {
			ToggleFontStyleAtSelected(FontStyle.Italic);
		};

		enableTimerButton.Click += (_, _) => {
			ToggleRoundTimer();
		};

		helpCodificationButton.Click += (_, _) => {
			aboutCodificationForm.ShowDialog();
		};
	}

	void InitControls()
	{
		// fontSelect
		foreach (var fontAndLabel in SS14Fonts)
			fontSelect.Items.Add(fontAndLabel);

		fontSelect.SelectedIndex = 0;

		fontSelect.Format += (_, e) => {
			var fontAndLabel = ((Font font, string label))e.ListItem!;
			e.Value = fontAndLabel.label;
		};

		// dateAndTimeTextBox
		//dateAndTimeTextBox.Text = 
	}

	void OpenFindAndReplaceForm()
	{
		findAndReplaceForm.Show();
	}

	void CreateNewFile()
	{
		openTemplateForm.Show();
	}

	void ToggleFontStyleAtSelected(FontStyle fontStyle)
	{
		if (richTextBox.SelectionFont != null)
		{
			Font currentFont = richTextBox.SelectionFont;
			FontStyle newStyle = currentFont.Style.HasFlag(fontStyle)
				? currentFont.Style & ~fontStyle // Убираем флаг
				: currentFont.Style & fontStyle; // Добавляем флаг

			richTextBox.SelectionFont = new Font(
				currentFont.FontFamily,
				currentFont.Size,
				newStyle);
		}
	}

	void UpdateDateAndTimeTextBoxContent()
	{

	}

	void ToggleRoundTimer()
	{
		if (roundTimer.Enabled)
		{
			roundTimer.Stop();
			dateAndTimeTextBox.ReadOnly = false;
		}
		else
		{
			roundTimer.Start();
			dateAndTimeTextBox.ReadOnly = true;
		}
	}
}
