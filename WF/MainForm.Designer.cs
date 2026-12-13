namespace NTDocuments;

partial class MainForm
{
	/// <summary>
	/// Required designer variable.
	/// </summary>
	private System.ComponentModel.IContainer components = null;

	/// <summary>
	/// Clean up any resources being used.
	/// </summary>
	/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
	protected override void Dispose(bool disposing)
	{
		if (disposing && (components != null))
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	#region Windows Form Designer generated code

	/// <summary>
	/// Required method for Designer support - do not modify
	/// the contents of this method with the code editor.
	/// </summary>
	private void InitializeComponent()
	{
		ToolStripSeparator аToolStripMenuItem;
		ToolStripMenuItem масштабToolStripMenuItem;
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
		scaleIncreaseToolStripMenuItem = new ToolStripMenuItem();
		scaleDecreaseToolStripMenuItem = new ToolStripMenuItem();
		scaleResetToolStripMenuItem = new ToolStripMenuItem();
		statusStrip1 = new StatusStrip();
		menuStrip1 = new MenuStrip();
		файлToolStripMenuItem = new ToolStripMenuItem();
		createToolStripMenuItem = new ToolStripMenuItem();
		openToolStripMenuItem = new ToolStripMenuItem();
		exportToolStripMenuItem = new ToolStripMenuItem();
		exportAsToolStripMenuItem = new ToolStripMenuItem();
		exportToShareBufferToolStripMenuItem = new ToolStripMenuItem();
		toolStripSeparator4 = new ToolStripSeparator();
		exitToolStripMenuItem = new ToolStripMenuItem();
		правкаToolStripMenuItem = new ToolStripMenuItem();
		redoToolStripMenuItem = new ToolStripMenuItem();
		undoToolStripMenuItem = new ToolStripMenuItem();
		removeToolStripMenuItem = new ToolStripMenuItem();
		copyToolStripMenuItem = new ToolStripMenuItem();
		pasteToolStripMenuItem = new ToolStripMenuItem();
		toolStripSeparator1 = new ToolStripSeparator();
		findToolStripMenuItem = new ToolStripMenuItem();
		findAndReplaceToolStripMenuItem = new ToolStripMenuItem();
		toolStripSeparator2 = new ToolStripSeparator();
		selectAllToolStripMenuItem = new ToolStripMenuItem();
		toolStripSeparator3 = new ToolStripSeparator();
		moveLineAboveToolStripMenuItem = new ToolStripMenuItem();
		moveLineBelowToolStripMenuItem = new ToolStripMenuItem();
		видToolStripMenuItem = new ToolStripMenuItem();
		statusBarToolStripMenuItem = new ToolStripMenuItem();
		справкаToolStripMenuItem = new ToolStripMenuItem();
		aboutToolStripMenuItem = new ToolStripMenuItem();
		gitHubRepoToolStripMenuItem = new ToolStripMenuItem();
		panel1 = new Panel();
		richTextBox1 = new RichTextBox();
		аToolStripMenuItem = new ToolStripSeparator();
		масштабToolStripMenuItem = new ToolStripMenuItem();
		menuStrip1.SuspendLayout();
		SuspendLayout();
		// 
		// аToolStripMenuItem
		// 
		аToolStripMenuItem.BackColor = SystemColors.Control;
		аToolStripMenuItem.Name = "аToolStripMenuItem";
		аToolStripMenuItem.Size = new Size(313, 6);
		// 
		// масштабToolStripMenuItem
		// 
		масштабToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { scaleIncreaseToolStripMenuItem, scaleDecreaseToolStripMenuItem, scaleResetToolStripMenuItem });
		масштабToolStripMenuItem.Name = "масштабToolStripMenuItem";
		масштабToolStripMenuItem.Size = new Size(180, 22);
		масштабToolStripMenuItem.Text = "Масштаб";
		// 
		// scaleIncreaseToolStripMenuItem
		// 
		scaleIncreaseToolStripMenuItem.Name = "scaleIncreaseToolStripMenuItem";
		scaleIncreaseToolStripMenuItem.ShortcutKeyDisplayString = "Ctrl+Plus";
		scaleIncreaseToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.Oemplus;
		scaleIncreaseToolStripMenuItem.Size = new Size(205, 22);
		scaleIncreaseToolStripMenuItem.Text = "Увеличить";
		// 
		// scaleDecreaseToolStripMenuItem
		// 
		scaleDecreaseToolStripMenuItem.Name = "scaleDecreaseToolStripMenuItem";
		scaleDecreaseToolStripMenuItem.ShortcutKeyDisplayString = "Ctrl+Minus";
		scaleDecreaseToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.OemMinus;
		scaleDecreaseToolStripMenuItem.Size = new Size(205, 22);
		scaleDecreaseToolStripMenuItem.Text = "Уменьшить";
		// 
		// scaleResetToolStripMenuItem
		// 
		scaleResetToolStripMenuItem.Name = "scaleResetToolStripMenuItem";
		scaleResetToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.D0;
		scaleResetToolStripMenuItem.Size = new Size(205, 22);
		scaleResetToolStripMenuItem.Text = "Сбросить";
		// 
		// statusStrip1
		// 
		statusStrip1.Location = new Point(0, 428);
		statusStrip1.Name = "statusStrip1";
		statusStrip1.Size = new Size(800, 22);
		statusStrip1.TabIndex = 1;
		statusStrip1.Text = "statusStrip1";
		// 
		// menuStrip1
		// 
		menuStrip1.BackColor = SystemColors.Window;
		menuStrip1.Items.AddRange(new ToolStripItem[] { файлToolStripMenuItem, правкаToolStripMenuItem, видToolStripMenuItem, справкаToolStripMenuItem });
		menuStrip1.Location = new Point(0, 0);
		menuStrip1.Name = "menuStrip1";
		menuStrip1.Size = new Size(800, 24);
		menuStrip1.TabIndex = 2;
		menuStrip1.Text = "menuStrip1";
		// 
		// файлToolStripMenuItem
		// 
		файлToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { createToolStripMenuItem, openToolStripMenuItem, exportToolStripMenuItem, exportAsToolStripMenuItem, exportToShareBufferToolStripMenuItem, toolStripSeparator4, exitToolStripMenuItem });
		файлToolStripMenuItem.Name = "файлToolStripMenuItem";
		файлToolStripMenuItem.Size = new Size(48, 20);
		файлToolStripMenuItem.Text = "Файл";
		// 
		// createToolStripMenuItem
		// 
		createToolStripMenuItem.BackColor = SystemColors.Control;
		createToolStripMenuItem.Name = "createToolStripMenuItem";
		createToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.N;
		createToolStripMenuItem.Size = new Size(231, 22);
		createToolStripMenuItem.Text = "Создать";
		// 
		// openToolStripMenuItem
		// 
		openToolStripMenuItem.BackColor = SystemColors.Control;
		openToolStripMenuItem.Name = "openToolStripMenuItem";
		openToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.O;
		openToolStripMenuItem.Size = new Size(231, 22);
		openToolStripMenuItem.Text = "Открыть";
		// 
		// exportToolStripMenuItem
		// 
		exportToolStripMenuItem.Name = "exportToolStripMenuItem";
		exportToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.S;
		exportToolStripMenuItem.Size = new Size(231, 22);
		exportToolStripMenuItem.Text = "Сохранить";
		// 
		// exportAsToolStripMenuItem
		// 
		exportAsToolStripMenuItem.Name = "exportAsToolStripMenuItem";
		exportAsToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.Shift | Keys.S;
		exportAsToolStripMenuItem.Size = new Size(231, 22);
		exportAsToolStripMenuItem.Text = "Сохранить как";
		// 
		// exportToShareBufferToolStripMenuItem
		// 
		exportToShareBufferToolStripMenuItem.Name = "exportToShareBufferToolStripMenuItem";
		exportToShareBufferToolStripMenuItem.Size = new Size(231, 22);
		exportToShareBufferToolStripMenuItem.Text = "Копировать в буфер обмена";
		// 
		// toolStripSeparator4
		// 
		toolStripSeparator4.Name = "toolStripSeparator4";
		toolStripSeparator4.Size = new Size(228, 6);
		// 
		// exitToolStripMenuItem
		// 
		exitToolStripMenuItem.Name = "exitToolStripMenuItem";
		exitToolStripMenuItem.Size = new Size(231, 22);
		exitToolStripMenuItem.Text = "Выход";
		// 
		// правкаToolStripMenuItem
		// 
		правкаToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { redoToolStripMenuItem, undoToolStripMenuItem, аToolStripMenuItem, removeToolStripMenuItem, copyToolStripMenuItem, pasteToolStripMenuItem, toolStripSeparator1, findToolStripMenuItem, findAndReplaceToolStripMenuItem, toolStripSeparator2, selectAllToolStripMenuItem, toolStripSeparator3, moveLineAboveToolStripMenuItem, moveLineBelowToolStripMenuItem });
		правкаToolStripMenuItem.Name = "правкаToolStripMenuItem";
		правкаToolStripMenuItem.Size = new Size(59, 20);
		правкаToolStripMenuItem.Text = "Правка";
		// 
		// redoToolStripMenuItem
		// 
		redoToolStripMenuItem.BackColor = SystemColors.Control;
		redoToolStripMenuItem.Name = "redoToolStripMenuItem";
		redoToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.Z;
		redoToolStripMenuItem.Size = new Size(316, 22);
		redoToolStripMenuItem.Text = "Отменить";
		redoToolStripMenuItem.ToolTipText = "Отмена последнего действия";
		// 
		// undoToolStripMenuItem
		// 
		undoToolStripMenuItem.BackColor = SystemColors.Control;
		undoToolStripMenuItem.Name = "undoToolStripMenuItem";
		undoToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.Y;
		undoToolStripMenuItem.Size = new Size(316, 22);
		undoToolStripMenuItem.Text = "Вернуть";
		undoToolStripMenuItem.ToolTipText = "Повторное выполнение последнего действия";
		// 
		// removeToolStripMenuItem
		// 
		removeToolStripMenuItem.BackColor = SystemColors.Control;
		removeToolStripMenuItem.Name = "removeToolStripMenuItem";
		removeToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.X;
		removeToolStripMenuItem.Size = new Size(316, 22);
		removeToolStripMenuItem.Text = "Вырезать";
		// 
		// copyToolStripMenuItem
		// 
		copyToolStripMenuItem.BackColor = SystemColors.Control;
		copyToolStripMenuItem.Name = "copyToolStripMenuItem";
		copyToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.C;
		copyToolStripMenuItem.Size = new Size(316, 22);
		copyToolStripMenuItem.Text = "Копировать";
		// 
		// pasteToolStripMenuItem
		// 
		pasteToolStripMenuItem.BackColor = SystemColors.Control;
		pasteToolStripMenuItem.Name = "pasteToolStripMenuItem";
		pasteToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.V;
		pasteToolStripMenuItem.Size = new Size(316, 22);
		pasteToolStripMenuItem.Text = "Вставить";
		// 
		// toolStripSeparator1
		// 
		toolStripSeparator1.BackColor = SystemColors.Control;
		toolStripSeparator1.Name = "toolStripSeparator1";
		toolStripSeparator1.Size = new Size(313, 6);
		// 
		// findToolStripMenuItem
		// 
		findToolStripMenuItem.BackColor = SystemColors.Control;
		findToolStripMenuItem.Name = "findToolStripMenuItem";
		findToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.F;
		findToolStripMenuItem.Size = new Size(316, 22);
		findToolStripMenuItem.Text = "Найти";
		// 
		// findAndReplaceToolStripMenuItem
		// 
		findAndReplaceToolStripMenuItem.BackColor = SystemColors.Control;
		findAndReplaceToolStripMenuItem.Name = "findAndReplaceToolStripMenuItem";
		findAndReplaceToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.H;
		findAndReplaceToolStripMenuItem.Size = new Size(316, 22);
		findAndReplaceToolStripMenuItem.Text = "Заменить";
		// 
		// toolStripSeparator2
		// 
		toolStripSeparator2.BackColor = SystemColors.Control;
		toolStripSeparator2.Name = "toolStripSeparator2";
		toolStripSeparator2.Size = new Size(313, 6);
		// 
		// selectAllToolStripMenuItem
		// 
		selectAllToolStripMenuItem.BackColor = SystemColors.Control;
		selectAllToolStripMenuItem.Name = "selectAllToolStripMenuItem";
		selectAllToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.A;
		selectAllToolStripMenuItem.Size = new Size(316, 22);
		selectAllToolStripMenuItem.Text = "Выделить всё";
		// 
		// toolStripSeparator3
		// 
		toolStripSeparator3.BackColor = SystemColors.Control;
		toolStripSeparator3.Name = "toolStripSeparator3";
		toolStripSeparator3.Size = new Size(313, 6);
		// 
		// moveLineAboveToolStripMenuItem
		// 
		moveLineAboveToolStripMenuItem.BackColor = SystemColors.Control;
		moveLineAboveToolStripMenuItem.Name = "moveLineAboveToolStripMenuItem";
		moveLineAboveToolStripMenuItem.ShortcutKeyDisplayString = "Alt+Arrow UP";
		moveLineAboveToolStripMenuItem.Size = new Size(316, 22);
		moveLineAboveToolStripMenuItem.Text = "Переместить строку вверх";
		// 
		// moveLineBelowToolStripMenuItem
		// 
		moveLineBelowToolStripMenuItem.BackColor = SystemColors.Control;
		moveLineBelowToolStripMenuItem.Name = "moveLineBelowToolStripMenuItem";
		moveLineBelowToolStripMenuItem.ShortcutKeyDisplayString = "Alt+Arrow DOWN";
		moveLineBelowToolStripMenuItem.Size = new Size(316, 22);
		moveLineBelowToolStripMenuItem.Text = "Переместить строку вниз";
		// 
		// видToolStripMenuItem
		// 
		видToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { масштабToolStripMenuItem, statusBarToolStripMenuItem });
		видToolStripMenuItem.Name = "видToolStripMenuItem";
		видToolStripMenuItem.Size = new Size(39, 20);
		видToolStripMenuItem.Text = "Вид";
		// 
		// statusBarToolStripMenuItem
		// 
		statusBarToolStripMenuItem.Checked = true;
		statusBarToolStripMenuItem.CheckState = CheckState.Checked;
		statusBarToolStripMenuItem.Name = "statusBarToolStripMenuItem";
		statusBarToolStripMenuItem.Size = new Size(180, 22);
		statusBarToolStripMenuItem.Text = "Строка состояния";
		// 
		// справкаToolStripMenuItem
		// 
		справкаToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { aboutToolStripMenuItem, gitHubRepoToolStripMenuItem });
		справкаToolStripMenuItem.Name = "справкаToolStripMenuItem";
		справкаToolStripMenuItem.Size = new Size(65, 20);
		справкаToolStripMenuItem.Text = "Справка";
		// 
		// aboutToolStripMenuItem
		// 
		aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
		aboutToolStripMenuItem.Size = new Size(187, 22);
		aboutToolStripMenuItem.Text = "О программе";
		// 
		// gitHubRepoToolStripMenuItem
		// 
		gitHubRepoToolStripMenuItem.Name = "gitHubRepoToolStripMenuItem";
		gitHubRepoToolStripMenuItem.Size = new Size(187, 22);
		gitHubRepoToolStripMenuItem.Text = "GitHub репозиторий";
		// 
		// panel1
		// 
		panel1.BackColor = Color.Gainsboro;
		panel1.Dock = DockStyle.Top;
		panel1.Location = new Point(0, 24);
		panel1.Name = "panel1";
		panel1.Size = new Size(800, 1);
		panel1.TabIndex = 3;
		// 
		// richTextBox1
		// 
		richTextBox1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
		richTextBox1.BorderStyle = BorderStyle.FixedSingle;
		richTextBox1.Location = new Point(187, 31);
		richTextBox1.Name = "richTextBox1";
		richTextBox1.Size = new Size(431, 394);
		richTextBox1.TabIndex = 4;
		richTextBox1.Text = "";
		// 
		// MainForm
		// 
		AutoScaleDimensions = new SizeF(7F, 15F);
		AutoScaleMode = AutoScaleMode.Font;
		ClientSize = new Size(800, 450);
		Controls.Add(richTextBox1);
		Controls.Add(panel1);
		Controls.Add(statusStrip1);
		Controls.Add(menuStrip1);
		Icon = (Icon)resources.GetObject("$this.Icon");
		MainMenuStrip = menuStrip1;
		Name = "MainForm";
		Text = "NTDocuments";
		menuStrip1.ResumeLayout(false);
		menuStrip1.PerformLayout();
		ResumeLayout(false);
		PerformLayout();
	}

	#endregion
	private StatusStrip statusStrip1;
	private MenuStrip menuStrip1;
	private ToolStripMenuItem файлToolStripMenuItem;
	private Panel panel1;
	private ToolStripMenuItem createToolStripMenuItem;
	private ToolStripMenuItem openToolStripMenuItem;
	private ToolStripMenuItem правкаToolStripMenuItem;
	private ToolStripMenuItem redoToolStripMenuItem;
	private ToolStripMenuItem undoToolStripMenuItem;
	private ToolStripMenuItem removeToolStripMenuItem;
	private ToolStripMenuItem copyToolStripMenuItem;
	private ToolStripMenuItem pasteToolStripMenuItem;
	private ToolStripSeparator toolStripSeparator1;
	private ToolStripMenuItem findToolStripMenuItem;
	private ToolStripMenuItem findAndReplaceToolStripMenuItem;
	private ToolStripSeparator toolStripSeparator2;
	private ToolStripMenuItem selectAllToolStripMenuItem;
	private ToolStripMenuItem видToolStripMenuItem;
	private ToolStripMenuItem масштабToolStripMenuItem;
	private ToolStripMenuItem scaleIncreaseToolStripMenuItem;
	private ToolStripMenuItem scaleDecreaseToolStripMenuItem;
	private ToolStripMenuItem scaleResetToolStripMenuItem;
	private ToolStripMenuItem statusBarToolStripMenuItem;
	private ToolStripMenuItem справкаToolStripMenuItem;
	private ToolStripMenuItem aboutToolStripMenuItem;
	private ToolStripMenuItem gitHubRepoToolStripMenuItem;
	private ToolStripSeparator toolStripSeparator3;
	private ToolStripMenuItem moveLineAboveToolStripMenuItem;
	private ToolStripMenuItem moveLineBelowToolStripMenuItem;
	private RichTextBox richTextBox1;
	private ToolStripSeparator toolStripSeparator4;
	private ToolStripMenuItem exitToolStripMenuItem;
	private ToolStripMenuItem exportToolStripMenuItem;
	private ToolStripMenuItem exportAsToolStripMenuItem;
	private ToolStripMenuItem exportToShareBufferToolStripMenuItem;
}