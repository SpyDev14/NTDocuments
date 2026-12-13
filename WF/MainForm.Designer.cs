namespace NTDocuments.WF;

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
		components = new System.ComponentModel.Container();
		ToolStripSeparator аToolStripMenuItem;
		ToolStripMenuItem масштабToolStripMenuItem;
		MenuStrip menuStrip1;
		Panel panel1;
		Label label1;
		GroupBox groupBox2;
		Label label5;
		Label label4;
		Label label2;
		Label label6;
		GroupBox groupBox1;
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
		Label label3;
		scaleIncreaseToolStripMenuItem = new ToolStripMenuItem();
		scaleDecreaseToolStripMenuItem = new ToolStripMenuItem();
		scaleResetToolStripMenuItem = new ToolStripMenuItem();
		файлToolStripMenuItem = new ToolStripMenuItem();
		createToolStripMenuItem = new ToolStripMenuItem();
		openToolStripMenuItem = new ToolStripMenuItem();
		exportToolStripMenuItem = new ToolStripMenuItem();
		exportAsToolStripMenuItem = new ToolStripMenuItem();
		exportToClipboardToolStripMenuItem = new ToolStripMenuItem();
		toolStripSeparator4 = new ToolStripSeparator();
		exitToolStripMenuItem = new ToolStripMenuItem();
		правкаToolStripMenuItem = new ToolStripMenuItem();
		redoToolStripMenuItem = new ToolStripMenuItem();
		undoToolStripMenuItem = new ToolStripMenuItem();
		cutToolStripMenuItem = new ToolStripMenuItem();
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
		textBox4 = new TextBox();
		dateAndTimeTextBox = new MaskedTextBox();
		enableTimerButton = new Button();
		textBox2 = new TextBox();
		textBox3 = new TextBox();
		helpCodificationButton = new Button();
		receiverCodeSelect = new ComboBox();
		senderCodeSelect = new ComboBox();
		documentNameTextBox = new TextBox();
		exportToSharedBufferButton = new Button();
		fontSelect = new ComboBox();
		panel2 = new Panel();
		panel3 = new Panel();
		richTextBox = new RichTextBox();
		editorContextMenuStrip = new ContextMenuStrip(components);
		toggleBoldToolStripMenuItem = new ToolStripMenuItem();
		toggleItalicToolStripMenuItem = new ToolStripMenuItem();
		выравниваниеToolStripMenuItem = new ToolStripMenuItem();
		alignByLeftToolStripMenuItem = new ToolStripMenuItem();
		alignByCenterToolStripMenuItem = new ToolStripMenuItem();
		alignByRightToolStripMenuItem = new ToolStripMenuItem();
		alignJustifyToolStripMenuItem = new ToolStripMenuItem();
		checkBox1 = new CheckBox();
		rawViewCheckBox = new CheckBox();
		checkBox2 = new CheckBox();
		setColorCheckBox = new CheckBox();
		pictureBox1 = new PictureBox();
		checkBox3 = new CheckBox();
		checkBox4 = new CheckBox();
		checkBox5 = new CheckBox();
		checkBox6 = new CheckBox();
		checkBox7 = new CheckBox();
		аToolStripMenuItem = new ToolStripSeparator();
		масштабToolStripMenuItem = new ToolStripMenuItem();
		menuStrip1 = new MenuStrip();
		panel1 = new Panel();
		label1 = new Label();
		groupBox2 = new GroupBox();
		label5 = new Label();
		label4 = new Label();
		label2 = new Label();
		label6 = new Label();
		groupBox1 = new GroupBox();
		label3 = new Label();
		menuStrip1.SuspendLayout();
		groupBox2.SuspendLayout();
		groupBox1.SuspendLayout();
		panel2.SuspendLayout();
		panel3.SuspendLayout();
		editorContextMenuStrip.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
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
		масштабToolStripMenuItem.Size = new Size(173, 22);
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
		// menuStrip1
		// 
		menuStrip1.BackColor = SystemColors.Control;
		menuStrip1.Items.AddRange(new ToolStripItem[] { файлToolStripMenuItem, правкаToolStripMenuItem, видToolStripMenuItem, справкаToolStripMenuItem });
		menuStrip1.Location = new Point(0, 0);
		menuStrip1.Name = "menuStrip1";
		menuStrip1.Size = new Size(832, 24);
		menuStrip1.TabIndex = 2;
		// 
		// файлToolStripMenuItem
		// 
		файлToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { createToolStripMenuItem, openToolStripMenuItem, exportToolStripMenuItem, exportAsToolStripMenuItem, exportToClipboardToolStripMenuItem, toolStripSeparator4, exitToolStripMenuItem });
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
		// exportToClipboardToolStripMenuItem
		// 
		exportToClipboardToolStripMenuItem.Name = "exportToClipboardToolStripMenuItem";
		exportToClipboardToolStripMenuItem.Size = new Size(231, 22);
		exportToClipboardToolStripMenuItem.Text = "Копировать в буфер обмена";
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
		правкаToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { redoToolStripMenuItem, undoToolStripMenuItem, аToolStripMenuItem, cutToolStripMenuItem, copyToolStripMenuItem, pasteToolStripMenuItem, toolStripSeparator1, findToolStripMenuItem, findAndReplaceToolStripMenuItem, toolStripSeparator2, selectAllToolStripMenuItem, toolStripSeparator3, moveLineAboveToolStripMenuItem, moveLineBelowToolStripMenuItem });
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
		// cutToolStripMenuItem
		// 
		cutToolStripMenuItem.BackColor = SystemColors.Control;
		cutToolStripMenuItem.Name = "cutToolStripMenuItem";
		cutToolStripMenuItem.ShortcutKeyDisplayString = "Ctrl+X";
		cutToolStripMenuItem.Size = new Size(316, 22);
		cutToolStripMenuItem.Text = "Вырезать";
		// 
		// copyToolStripMenuItem
		// 
		copyToolStripMenuItem.BackColor = SystemColors.Control;
		copyToolStripMenuItem.Name = "copyToolStripMenuItem";
		copyToolStripMenuItem.ShortcutKeyDisplayString = "Ctrl+C";
		copyToolStripMenuItem.Size = new Size(316, 22);
		copyToolStripMenuItem.Text = "Копировать";
		// 
		// pasteToolStripMenuItem
		// 
		pasteToolStripMenuItem.BackColor = SystemColors.Control;
		pasteToolStripMenuItem.Name = "pasteToolStripMenuItem";
		pasteToolStripMenuItem.ShortcutKeyDisplayString = "Ctrl+V";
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
		selectAllToolStripMenuItem.ShortcutKeyDisplayString = "Ctrl+A";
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
		statusBarToolStripMenuItem.Size = new Size(173, 22);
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
		panel1.BackColor = SystemColors.ActiveBorder;
		panel1.Dock = DockStyle.Top;
		panel1.Location = new Point(0, 24);
		panel1.Name = "panel1";
		panel1.Size = new Size(832, 1);
		panel1.TabIndex = 3;
		// 
		// label1
		// 
		label1.Location = new Point(9, 32);
		label1.Name = "label1";
		label1.Size = new Size(221, 18);
		label1.TabIndex = 4;
		label1.Text = "Название файла:";
		label1.TextAlign = ContentAlignment.MiddleLeft;
		// 
		// groupBox2
		// 
		groupBox2.Controls.Add(textBox4);
		groupBox2.Controls.Add(label5);
		groupBox2.Controls.Add(dateAndTimeTextBox);
		groupBox2.Controls.Add(label4);
		groupBox2.Controls.Add(enableTimerButton);
		groupBox2.Controls.Add(textBox2);
		groupBox2.Controls.Add(label2);
		groupBox2.Controls.Add(textBox3);
		groupBox2.Controls.Add(label6);
		groupBox2.Location = new Point(12, 84);
		groupBox2.Name = "groupBox2";
		groupBox2.Size = new Size(218, 216);
		groupBox2.TabIndex = 7;
		groupBox2.TabStop = false;
		groupBox2.Text = "Общий контекст";
		// 
		// textBox4
		// 
		textBox4.Location = new Point(7, 135);
		textBox4.Name = "textBox4";
		textBox4.PlaceholderText = "Station XX-000";
		textBox4.Size = new Size(205, 23);
		textBox4.TabIndex = 15;
		// 
		// label5
		// 
		label5.AutoSize = true;
		label5.Location = new Point(5, 117);
		label5.Name = "label5";
		label5.Size = new Size(56, 15);
		label5.TabIndex = 14;
		label5.Text = "Станция:";
		// 
		// dateAndTimeTextBox
		// 
		dateAndTimeTextBox.Location = new Point(7, 184);
		dateAndTimeTextBox.Mask = "00/00/\\3\\000 90:00";
		dateAndTimeTextBox.Name = "dateAndTimeTextBox";
		dateAndTimeTextBox.Size = new Size(113, 23);
		dateAndTimeTextBox.TabIndex = 13;
		dateAndTimeTextBox.ValidatingType = typeof(DateTime);
		// 
		// label4
		// 
		label4.AutoSize = true;
		label4.Location = new Point(5, 166);
		label4.Name = "label4";
		label4.Size = new Size(179, 15);
		label4.TabIndex = 10;
		label4.Text = "Дата и время от начала смены:";
		// 
		// enableTimerButton
		// 
		enableTimerButton.Location = new Point(126, 184);
		enableTimerButton.Name = "enableTimerButton";
		enableTimerButton.Size = new Size(86, 23);
		enableTimerButton.TabIndex = 8;
		enableTimerButton.Text = "Вкл. таймер";
		enableTimerButton.UseVisualStyleBackColor = true;
		// 
		// textBox2
		// 
		textBox2.Location = new Point(7, 86);
		textBox2.Name = "textBox2";
		textBox2.PlaceholderText = "Капитан";
		textBox2.Size = new Size(205, 23);
		textBox2.TabIndex = 5;
		// 
		// label2
		// 
		label2.AutoSize = true;
		label2.Location = new Point(5, 68);
		label2.Name = "label2";
		label2.Size = new Size(133, 15);
		label2.TabIndex = 4;
		label2.Text = "Должность (без сокр.):";
		// 
		// textBox3
		// 
		textBox3.Location = new Point(7, 37);
		textBox3.Name = "textBox3";
		textBox3.PlaceholderText = "Пётра Чернозубина";
		textBox3.Size = new Size(205, 23);
		textBox3.TabIndex = 2;
		// 
		// label6
		// 
		label6.AutoSize = true;
		label6.Location = new Point(5, 19);
		label6.Name = "label6";
		label6.Size = new Size(90, 15);
		label6.TabIndex = 3;
		label6.Text = "От кого (ФИО):";
		// 
		// groupBox1
		// 
		groupBox1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
		groupBox1.Controls.Add(helpCodificationButton);
		groupBox1.Controls.Add(receiverCodeSelect);
		groupBox1.Controls.Add(senderCodeSelect);
		groupBox1.Controls.Add(label3);
		groupBox1.Location = new Point(12, 316);
		groupBox1.Name = "groupBox1";
		groupBox1.Size = new Size(218, 118);
		groupBox1.TabIndex = 8;
		groupBox1.TabStop = false;
		groupBox1.Text = "Контекст документа";
		// 
		// helpCodificationButton
		// 
		helpCodificationButton.BackgroundImage = (Image)resources.GetObject("helpCodificationButton.BackgroundImage");
		helpCodificationButton.BackgroundImageLayout = ImageLayout.Stretch;
		helpCodificationButton.Location = new Point(189, 37);
		helpCodificationButton.Name = "helpCodificationButton";
		helpCodificationButton.Size = new Size(23, 23);
		helpCodificationButton.TabIndex = 3;
		helpCodificationButton.UseVisualStyleBackColor = true;
		// 
		// receiverCodeSelect
		// 
		receiverCodeSelect.FormattingEnabled = true;
		receiverCodeSelect.Items.AddRange(new object[] { "ЦК", "КОМ", "ПД", "СБ", "ЮР", "МЕД", "ИНЖ", "НИО", "СНБ", "СРВ" });
		receiverCodeSelect.Location = new Point(98, 37);
		receiverCodeSelect.Name = "receiverCodeSelect";
		receiverCodeSelect.Size = new Size(85, 23);
		receiverCodeSelect.TabIndex = 2;
		receiverCodeSelect.Text = "<КОД>";
		// 
		// senderCodeSelect
		// 
		senderCodeSelect.FlatStyle = FlatStyle.System;
		senderCodeSelect.FormattingEnabled = true;
		senderCodeSelect.Items.AddRange(new object[] { "ЦК", "КОМ", "ПД", "СБ", "ЮР", "МЕД", "ИНЖ", "НИО", "СНБ", "СРВ" });
		senderCodeSelect.Location = new Point(7, 37);
		senderCodeSelect.Name = "senderCodeSelect";
		senderCodeSelect.Size = new Size(85, 23);
		senderCodeSelect.TabIndex = 1;
		senderCodeSelect.Text = "<КОД>";
		// 
		// label3
		// 
		label3.AutoSize = true;
		label3.Location = new Point(4, 19);
		label3.Name = "label3";
		label3.Size = new Size(147, 15);
		label3.TabIndex = 0;
		label3.Text = "Кодификация (от - кому):";
		// 
		// documentNameTextBox
		// 
		documentNameTextBox.Location = new Point(12, 53);
		documentNameTextBox.Name = "documentNameTextBox";
		documentNameTextBox.Size = new Size(218, 23);
		documentNameTextBox.TabIndex = 5;
		// 
		// exportToSharedBufferButton
		// 
		exportToSharedBufferButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
		exportToSharedBufferButton.Location = new Point(12, 440);
		exportToSharedBufferButton.Name = "exportToSharedBufferButton";
		exportToSharedBufferButton.Size = new Size(218, 23);
		exportToSharedBufferButton.TabIndex = 10;
		exportToSharedBufferButton.Text = "Копировать";
		exportToSharedBufferButton.UseVisualStyleBackColor = true;
		// 
		// fontSelect
		// 
		fontSelect.DropDownStyle = ComboBoxStyle.DropDownList;
		fontSelect.FormattingEnabled = true;
		fontSelect.Location = new Point(236, 30);
		fontSelect.Name = "fontSelect";
		fontSelect.Size = new Size(97, 23);
		fontSelect.TabIndex = 12;
		// 
		// panel2
		// 
		panel2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
		panel2.BackColor = SystemColors.ControlLight;
		panel2.BorderStyle = BorderStyle.Fixed3D;
		panel2.Controls.Add(panel3);
		panel2.Location = new Point(236, 57);
		panel2.Name = "panel2";
		panel2.Size = new Size(584, 406);
		panel2.TabIndex = 13;
		// 
		// panel3
		// 
		panel3.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
		panel3.AutoSize = true;
		panel3.BackColor = Color.White;
		panel3.Controls.Add(richTextBox);
		panel3.Location = new Point(16, 16);
		panel3.Name = "panel3";
		panel3.Size = new Size(548, 388);
		panel3.TabIndex = 0;
		// 
		// richTextBox
		// 
		richTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
		richTextBox.BorderStyle = BorderStyle.None;
		richTextBox.ContextMenuStrip = editorContextMenuStrip;
		richTextBox.Font = new Font("Noto Sans", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
		richTextBox.Location = new Point(24, 24);
		richTextBox.MinimumSize = new Size(500, 300);
		richTextBox.Name = "richTextBox";
		richTextBox.Size = new Size(500, 364);
		richTextBox.TabIndex = 0;
		richTextBox.Text = "";
		// 
		// editorContextMenuStrip
		// 
		editorContextMenuStrip.Items.AddRange(new ToolStripItem[] { toggleBoldToolStripMenuItem, toggleItalicToolStripMenuItem, выравниваниеToolStripMenuItem });
		editorContextMenuStrip.Name = "editorContextMenuStrip";
		editorContextMenuStrip.Size = new Size(191, 70);
		// 
		// toggleBoldToolStripMenuItem
		// 
		toggleBoldToolStripMenuItem.Name = "toggleBoldToolStripMenuItem";
		toggleBoldToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.B;
		toggleBoldToolStripMenuItem.Size = new Size(190, 22);
		toggleBoldToolStripMenuItem.Text = "Полужирный";
		// 
		// toggleItalicToolStripMenuItem
		// 
		toggleItalicToolStripMenuItem.Name = "toggleItalicToolStripMenuItem";
		toggleItalicToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.I;
		toggleItalicToolStripMenuItem.Size = new Size(190, 22);
		toggleItalicToolStripMenuItem.Text = "Курсив";
		// 
		// выравниваниеToolStripMenuItem
		// 
		выравниваниеToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { alignByLeftToolStripMenuItem, alignByCenterToolStripMenuItem, alignByRightToolStripMenuItem, alignJustifyToolStripMenuItem });
		выравниваниеToolStripMenuItem.Name = "выравниваниеToolStripMenuItem";
		выравниваниеToolStripMenuItem.Size = new Size(190, 22);
		выравниваниеToolStripMenuItem.Text = "Выравнивание";
		// 
		// alignByLeftToolStripMenuItem
		// 
		alignByLeftToolStripMenuItem.Name = "alignByLeftToolStripMenuItem";
		alignByLeftToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.L;
		alignByLeftToolStripMenuItem.Size = new Size(214, 22);
		alignByLeftToolStripMenuItem.Text = "По левому краю";
		// 
		// alignByCenterToolStripMenuItem
		// 
		alignByCenterToolStripMenuItem.Name = "alignByCenterToolStripMenuItem";
		alignByCenterToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.E;
		alignByCenterToolStripMenuItem.Size = new Size(214, 22);
		alignByCenterToolStripMenuItem.Text = "По центру";
		// 
		// alignByRightToolStripMenuItem
		// 
		alignByRightToolStripMenuItem.Name = "alignByRightToolStripMenuItem";
		alignByRightToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.R;
		alignByRightToolStripMenuItem.Size = new Size(214, 22);
		alignByRightToolStripMenuItem.Text = "По правому краю";
		// 
		// alignJustifyToolStripMenuItem
		// 
		alignJustifyToolStripMenuItem.Name = "alignJustifyToolStripMenuItem";
		alignJustifyToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.J;
		alignJustifyToolStripMenuItem.Size = new Size(214, 22);
		alignJustifyToolStripMenuItem.Text = "По ширине";
		// 
		// checkBox1
		// 
		checkBox1.Appearance = Appearance.Button;
		checkBox1.AutoSize = true;
		checkBox1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
		checkBox1.Location = new Point(341, 29);
		checkBox1.Name = "checkBox1";
		checkBox1.Size = new Size(25, 25);
		checkBox1.TabIndex = 1;
		checkBox1.Text = "B";
		checkBox1.TextAlign = ContentAlignment.MiddleCenter;
		checkBox1.UseVisualStyleBackColor = true;
		// 
		// rawViewCheckBox
		// 
		rawViewCheckBox.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		rawViewCheckBox.Appearance = Appearance.Button;
		rawViewCheckBox.AutoSize = true;
		rawViewCheckBox.Location = new Point(728, 29);
		rawViewCheckBox.Name = "rawViewCheckBox";
		rawViewCheckBox.Size = new Size(92, 25);
		rawViewCheckBox.TabIndex = 17;
		rawViewCheckBox.Text = "Смотреть код";
		rawViewCheckBox.TextAlign = ContentAlignment.MiddleCenter;
		rawViewCheckBox.UseVisualStyleBackColor = true;
		// 
		// checkBox2
		// 
		checkBox2.Appearance = Appearance.Button;
		checkBox2.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 204);
		checkBox2.Location = new Point(369, 29);
		checkBox2.Name = "checkBox2";
		checkBox2.Size = new Size(25, 25);
		checkBox2.TabIndex = 18;
		checkBox2.Text = "I";
		checkBox2.TextAlign = ContentAlignment.MiddleCenter;
		checkBox2.UseVisualStyleBackColor = true;
		// 
		// setColorCheckBox
		// 
		setColorCheckBox.Appearance = Appearance.Button;
		setColorCheckBox.BackgroundImage = (Image)resources.GetObject("setColorCheckBox.BackgroundImage");
		setColorCheckBox.BackgroundImageLayout = ImageLayout.Stretch;
		setColorCheckBox.Font = new Font("Segoe UI", 9F, FontStyle.Underline, GraphicsUnit.Point, 204);
		setColorCheckBox.Location = new Point(397, 29);
		setColorCheckBox.Name = "setColorCheckBox";
		setColorCheckBox.Size = new Size(25, 25);
		setColorCheckBox.TabIndex = 19;
		setColorCheckBox.TextAlign = ContentAlignment.MiddleCenter;
		setColorCheckBox.UseVisualStyleBackColor = true;
		// 
		// pictureBox1
		// 
		pictureBox1.BackColor = Color.Yellow;
		pictureBox1.BorderStyle = BorderStyle.Fixed3D;
		pictureBox1.Location = new Point(426, 30);
		pictureBox1.Name = "pictureBox1";
		pictureBox1.Size = new Size(24, 24);
		pictureBox1.TabIndex = 20;
		pictureBox1.TabStop = false;
		// 
		// checkBox3
		// 
		checkBox3.Appearance = Appearance.Button;
		checkBox3.BackgroundImage = (Image)resources.GetObject("checkBox3.BackgroundImage");
		checkBox3.BackgroundImageLayout = ImageLayout.Stretch;
		checkBox3.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
		checkBox3.Location = new Point(461, 29);
		checkBox3.Name = "checkBox3";
		checkBox3.Size = new Size(25, 25);
		checkBox3.TabIndex = 21;
		checkBox3.TextAlign = ContentAlignment.MiddleCenter;
		checkBox3.UseVisualStyleBackColor = true;
		// 
		// checkBox4
		// 
		checkBox4.Appearance = Appearance.Button;
		checkBox4.BackgroundImage = (Image)resources.GetObject("checkBox4.BackgroundImage");
		checkBox4.BackgroundImageLayout = ImageLayout.Stretch;
		checkBox4.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
		checkBox4.Location = new Point(489, 29);
		checkBox4.Name = "checkBox4";
		checkBox4.Size = new Size(25, 25);
		checkBox4.TabIndex = 22;
		checkBox4.TextAlign = ContentAlignment.MiddleCenter;
		checkBox4.UseVisualStyleBackColor = true;
		// 
		// checkBox5
		// 
		checkBox5.Appearance = Appearance.Button;
		checkBox5.BackgroundImage = (Image)resources.GetObject("checkBox5.BackgroundImage");
		checkBox5.BackgroundImageLayout = ImageLayout.Stretch;
		checkBox5.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
		checkBox5.Location = new Point(524, 29);
		checkBox5.Name = "checkBox5";
		checkBox5.Size = new Size(25, 25);
		checkBox5.TabIndex = 23;
		checkBox5.TextAlign = ContentAlignment.MiddleCenter;
		checkBox5.UseVisualStyleBackColor = true;
		// 
		// checkBox6
		// 
		checkBox6.Appearance = Appearance.Button;
		checkBox6.BackgroundImage = (Image)resources.GetObject("checkBox6.BackgroundImage");
		checkBox6.BackgroundImageLayout = ImageLayout.Stretch;
		checkBox6.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
		checkBox6.Location = new Point(553, 29);
		checkBox6.Name = "checkBox6";
		checkBox6.Size = new Size(25, 25);
		checkBox6.TabIndex = 24;
		checkBox6.TextAlign = ContentAlignment.MiddleCenter;
		checkBox6.UseVisualStyleBackColor = true;
		// 
		// checkBox7
		// 
		checkBox7.Appearance = Appearance.Button;
		checkBox7.BackgroundImage = (Image)resources.GetObject("checkBox7.BackgroundImage");
		checkBox7.BackgroundImageLayout = ImageLayout.Stretch;
		checkBox7.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
		checkBox7.Location = new Point(582, 29);
		checkBox7.Name = "checkBox7";
		checkBox7.Size = new Size(25, 25);
		checkBox7.TabIndex = 25;
		checkBox7.TextAlign = ContentAlignment.MiddleCenter;
		checkBox7.UseVisualStyleBackColor = true;
		// 
		// MainForm
		// 
		AutoScaleDimensions = new SizeF(7F, 15F);
		AutoScaleMode = AutoScaleMode.Font;
		ClientSize = new Size(832, 475);
		Controls.Add(checkBox7);
		Controls.Add(checkBox6);
		Controls.Add(checkBox5);
		Controls.Add(checkBox4);
		Controls.Add(checkBox3);
		Controls.Add(pictureBox1);
		Controls.Add(setColorCheckBox);
		Controls.Add(checkBox2);
		Controls.Add(rawViewCheckBox);
		Controls.Add(checkBox1);
		Controls.Add(panel2);
		Controls.Add(fontSelect);
		Controls.Add(exportToSharedBufferButton);
		Controls.Add(groupBox1);
		Controls.Add(groupBox2);
		Controls.Add(documentNameTextBox);
		Controls.Add(label1);
		Controls.Add(panel1);
		Controls.Add(menuStrip1);
		Icon = (Icon)resources.GetObject("$this.Icon");
		MainMenuStrip = menuStrip1;
		MinimumSize = new Size(762, 464);
		Name = "MainForm";
		Text = "NTDocuments";
		menuStrip1.ResumeLayout(false);
		menuStrip1.PerformLayout();
		groupBox2.ResumeLayout(false);
		groupBox2.PerformLayout();
		groupBox1.ResumeLayout(false);
		groupBox1.PerformLayout();
		panel2.ResumeLayout(false);
		panel2.PerformLayout();
		panel3.ResumeLayout(false);
		editorContextMenuStrip.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		ResumeLayout(false);
		PerformLayout();
	}

	#endregion
	private ToolStripMenuItem createToolStripMenuItem;
	private ToolStripMenuItem openToolStripMenuItem;
	private ToolStripMenuItem redoToolStripMenuItem;
	private ToolStripMenuItem undoToolStripMenuItem;
	private ToolStripMenuItem cutToolStripMenuItem;
	private ToolStripMenuItem copyToolStripMenuItem;
	private ToolStripMenuItem pasteToolStripMenuItem;
	private ToolStripMenuItem findToolStripMenuItem;
	private ToolStripMenuItem findAndReplaceToolStripMenuItem;
	private ToolStripMenuItem selectAllToolStripMenuItem;
	private ToolStripMenuItem scaleIncreaseToolStripMenuItem;
	private ToolStripMenuItem scaleDecreaseToolStripMenuItem;
	private ToolStripMenuItem scaleResetToolStripMenuItem;
	private ToolStripMenuItem statusBarToolStripMenuItem;
	private ToolStripMenuItem aboutToolStripMenuItem;
	private ToolStripMenuItem gitHubRepoToolStripMenuItem;
	private ToolStripMenuItem moveLineAboveToolStripMenuItem;
	private ToolStripMenuItem moveLineBelowToolStripMenuItem;
	private ToolStripMenuItem exitToolStripMenuItem;
	private ToolStripMenuItem exportToolStripMenuItem;
	private ToolStripMenuItem exportAsToolStripMenuItem;
	private ToolStripMenuItem exportToClipboardToolStripMenuItem;
	private ToolStripMenuItem файлToolStripMenuItem;
	private ToolStripSeparator toolStripSeparator4;
	private ToolStripMenuItem правкаToolStripMenuItem;
	private ToolStripSeparator toolStripSeparator1;
	private ToolStripSeparator toolStripSeparator2;
	private ToolStripSeparator toolStripSeparator3;
	private ToolStripMenuItem видToolStripMenuItem;
	private ToolStripMenuItem справкаToolStripMenuItem;
	private TextBox documentNameTextBox;
	private TextBox textBox4;
	private MaskedTextBox dateAndTimeTextBox;
	private Button enableTimerButton;
	private TextBox textBox2;
	private TextBox textBox3;
	private ComboBox receiverCodeSelect;
	private ComboBox senderCodeSelect;
	private Button exportToSharedBufferButton;
	private ComboBox fontSelect;
	private Panel panel2;
	private CheckBox checkBox1;
	private CheckBox rawViewCheckBox;
	private CheckBox checkBox2;
	private CheckBox setColorCheckBox;
	private PictureBox pictureBox1;
	private CheckBox checkBox3;
	private CheckBox checkBox4;
	private CheckBox checkBox5;
	private CheckBox checkBox6;
	private CheckBox checkBox7;
	private Panel panel3;
	private RichTextBox richTextBox;
	private ContextMenuStrip editorContextMenuStrip;
	private ToolStripMenuItem toggleBoldToolStripMenuItem;
	private ToolStripMenuItem toggleItalicToolStripMenuItem;
	private ToolStripMenuItem выравниваниеToolStripMenuItem;
	private ToolStripMenuItem alignByLeftToolStripMenuItem;
	private ToolStripMenuItem alignByCenterToolStripMenuItem;
	private ToolStripMenuItem alignByRightToolStripMenuItem;
	private ToolStripMenuItem alignJustifyToolStripMenuItem;
	private Button helpCodificationButton;
}