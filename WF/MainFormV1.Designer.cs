namespace NTDocuments.WF;

partial class MainFormV1
{
	/// <summary>
	///  Required designer variable.
	/// </summary>
	private System.ComponentModel.IContainer components = null;

	/// <summary>
	///  Clean up any resources being used.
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
	///  Required method for Designer support - do not modify
	///  the contents of this method with the code editor.
	/// </summary>
	private void InitializeComponent()
	{
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainFormV1));
		tabControl1 = new TabControl();
		tabPage1 = new TabPage();
		richTextBox1 = new RichTextBox();
		tabPage2 = new TabPage();
		richTextBox2 = new RichTextBox();
		textBox1 = new TextBox();
		label1 = new Label();
		groupBox1 = new GroupBox();
		maskedTextBox1 = new MaskedTextBox();
		maskedTextBox2 = new MaskedTextBox();
		button2 = new Button();
		label4 = new Label();
		button1 = new Button();
		label3 = new Label();
		textBox2 = new TextBox();
		label2 = new Label();
		toolStrip1 = new ToolStrip();
		toolStripDropDownButton1 = new ToolStripDropDownButton();
		соToolStripMenuItem = new ToolStripMenuItem();
		открытьToolStripMenuItem = new ToolStripMenuItem();
		экспортToolStripMenuItem = new ToolStripMenuItem();
		копироватьВБуферОбменаToolStripMenuItem = new ToolStripMenuItem();
		сохранитьКакToolStripMenuItem = new ToolStripMenuItem();
		сохранитьВАрхивToolStripMenuItem = new ToolStripMenuItem();
		button3 = new Button();
		textBox3 = new TextBox();
		label5 = new Label();
		textBox4 = new TextBox();
		tabControl1.SuspendLayout();
		tabPage1.SuspendLayout();
		tabPage2.SuspendLayout();
		groupBox1.SuspendLayout();
		toolStrip1.SuspendLayout();
		SuspendLayout();
		// 
		// tabControl1
		// 
		tabControl1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
		tabControl1.Controls.Add(tabPage1);
		tabControl1.Controls.Add(tabPage2);
		tabControl1.Location = new Point(236, 28);
		tabControl1.Name = "tabControl1";
		tabControl1.SelectedIndex = 0;
		tabControl1.Size = new Size(444, 408);
		tabControl1.TabIndex = 1;
		// 
		// tabPage1
		// 
		tabPage1.Controls.Add(richTextBox1);
		tabPage1.Location = new Point(4, 24);
		tabPage1.Name = "tabPage1";
		tabPage1.Padding = new Padding(3);
		tabPage1.Size = new Size(436, 380);
		tabPage1.TabIndex = 0;
		tabPage1.Text = "tabPage1";
		tabPage1.UseVisualStyleBackColor = true;
		// 
		// richTextBox1
		// 
		richTextBox1.Dock = DockStyle.Fill;
		richTextBox1.Location = new Point(3, 3);
		richTextBox1.Name = "richTextBox1";
		richTextBox1.Size = new Size(430, 374);
		richTextBox1.TabIndex = 0;
		richTextBox1.Text = "";
		// 
		// tabPage2
		// 
		tabPage2.Controls.Add(richTextBox2);
		tabPage2.Location = new Point(4, 24);
		tabPage2.Name = "tabPage2";
		tabPage2.Padding = new Padding(3);
		tabPage2.Size = new Size(436, 380);
		tabPage2.TabIndex = 1;
		tabPage2.Text = "tabPage2";
		tabPage2.UseVisualStyleBackColor = true;
		// 
		// richTextBox2
		// 
		richTextBox2.Dock = DockStyle.Fill;
		richTextBox2.Location = new Point(3, 3);
		richTextBox2.Name = "richTextBox2";
		richTextBox2.Size = new Size(430, 374);
		richTextBox2.TabIndex = 0;
		richTextBox2.Text = "";
		// 
		// textBox1
		// 
		textBox1.Location = new Point(7, 37);
		textBox1.Name = "textBox1";
		textBox1.PlaceholderText = "Пётра Чернозубина";
		textBox1.Size = new Size(205, 23);
		textBox1.TabIndex = 2;
		// 
		// label1
		// 
		label1.AutoSize = true;
		label1.Location = new Point(5, 19);
		label1.Name = "label1";
		label1.Size = new Size(90, 15);
		label1.TabIndex = 3;
		label1.Text = "От кого (ФИО):";
		// 
		// groupBox1
		// 
		groupBox1.Controls.Add(textBox4);
		groupBox1.Controls.Add(label5);
		groupBox1.Controls.Add(maskedTextBox1);
		groupBox1.Controls.Add(maskedTextBox2);
		groupBox1.Controls.Add(button2);
		groupBox1.Controls.Add(label4);
		groupBox1.Controls.Add(button1);
		groupBox1.Controls.Add(label3);
		groupBox1.Controls.Add(textBox2);
		groupBox1.Controls.Add(label2);
		groupBox1.Controls.Add(textBox1);
		groupBox1.Controls.Add(label1);
		groupBox1.Location = new Point(12, 57);
		groupBox1.Name = "groupBox1";
		groupBox1.Size = new Size(218, 264);
		groupBox1.TabIndex = 4;
		groupBox1.TabStop = false;
		groupBox1.Text = "Контекст";
		// 
		// maskedTextBox1
		// 
		maskedTextBox1.Location = new Point(7, 184);
		maskedTextBox1.Mask = "00.00.00";
		maskedTextBox1.Name = "maskedTextBox1";
		maskedTextBox1.Size = new Size(133, 23);
		maskedTextBox1.TabIndex = 13;
		maskedTextBox1.ValidatingType = typeof(DateTime);
		maskedTextBox1.MaskInputRejected += maskedTextBox1_MaskInputRejected;
		// 
		// maskedTextBox2
		// 
		maskedTextBox2.Location = new Point(7, 233);
		maskedTextBox2.Mask = "00:00";
		maskedTextBox2.Name = "maskedTextBox2";
		maskedTextBox2.Size = new Size(130, 23);
		maskedTextBox2.TabIndex = 12;
		maskedTextBox2.ValidatingType = typeof(DateTime);
		// 
		// button2
		// 
		button2.Location = new Point(146, 184);
		button2.Name = "button2";
		button2.Size = new Size(67, 23);
		button2.TabIndex = 11;
		button2.Text = "Сегодня";
		button2.UseVisualStyleBackColor = true;
		// 
		// label4
		// 
		label4.AutoSize = true;
		label4.Location = new Point(5, 166);
		label4.Name = "label4";
		label4.Size = new Size(32, 15);
		label4.TabIndex = 10;
		label4.Text = "Дата";
		// 
		// button1
		// 
		button1.Location = new Point(143, 233);
		button1.Name = "button1";
		button1.Size = new Size(67, 23);
		button1.TabIndex = 8;
		button1.Text = "Таймер";
		button1.UseVisualStyleBackColor = true;
		// 
		// label3
		// 
		label3.AutoSize = true;
		label3.Location = new Point(4, 216);
		label3.Name = "label3";
		label3.Size = new Size(139, 15);
		label3.TabIndex = 6;
		label3.Text = "Время от начала смены";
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
		// toolStrip1
		// 
		toolStrip1.GripStyle = ToolStripGripStyle.Hidden;
		toolStrip1.Items.AddRange(new ToolStripItem[] { toolStripDropDownButton1 });
		toolStrip1.Location = new Point(0, 0);
		toolStrip1.Name = "toolStrip1";
		toolStrip1.Size = new Size(796, 25);
		toolStrip1.TabIndex = 5;
		toolStrip1.Text = "toolStrip1";
		// 
		// toolStripDropDownButton1
		// 
		toolStripDropDownButton1.DisplayStyle = ToolStripItemDisplayStyle.Text;
		toolStripDropDownButton1.DropDownItems.AddRange(new ToolStripItem[] { соToolStripMenuItem, открытьToolStripMenuItem, экспортToolStripMenuItem });
		toolStripDropDownButton1.Image = (Image)resources.GetObject("toolStripDropDownButton1.Image");
		toolStripDropDownButton1.ImageTransparentColor = Color.Magenta;
		toolStripDropDownButton1.Name = "toolStripDropDownButton1";
		toolStripDropDownButton1.Size = new Size(49, 22);
		toolStripDropDownButton1.Text = "Файл";
		// 
		// соToolStripMenuItem
		// 
		соToolStripMenuItem.Name = "соToolStripMenuItem";
		соToolStripMenuItem.Size = new Size(121, 22);
		соToolStripMenuItem.Text = "Создать";
		// 
		// открытьToolStripMenuItem
		// 
		открытьToolStripMenuItem.Name = "открытьToolStripMenuItem";
		открытьToolStripMenuItem.Size = new Size(121, 22);
		открытьToolStripMenuItem.Text = "Открыть";
		// 
		// экспортToolStripMenuItem
		// 
		экспортToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { копироватьВБуферОбменаToolStripMenuItem, сохранитьКакToolStripMenuItem, сохранитьВАрхивToolStripMenuItem });
		экспортToolStripMenuItem.Name = "экспортToolStripMenuItem";
		экспортToolStripMenuItem.Size = new Size(121, 22);
		экспортToolStripMenuItem.Text = "Экспорт";
		// 
		// копироватьВБуферОбменаToolStripMenuItem
		// 
		копироватьВБуферОбменаToolStripMenuItem.Name = "копироватьВБуферОбменаToolStripMenuItem";
		копироватьВБуферОбменаToolStripMenuItem.Size = new Size(231, 22);
		копироватьВБуферОбменаToolStripMenuItem.Text = "Копировать в буфер обмена";
		// 
		// сохранитьКакToolStripMenuItem
		// 
		сохранитьКакToolStripMenuItem.Name = "сохранитьКакToolStripMenuItem";
		сохранитьКакToolStripMenuItem.Size = new Size(231, 22);
		сохранитьКакToolStripMenuItem.Text = "Сохранить как";
		// 
		// сохранитьВАрхивToolStripMenuItem
		// 
		сохранитьВАрхивToolStripMenuItem.Name = "сохранитьВАрхивToolStripMenuItem";
		сохранитьВАрхивToolStripMenuItem.Size = new Size(231, 22);
		сохранитьВАрхивToolStripMenuItem.Text = "Сохранить в архив";
		// 
		// button3
		// 
		button3.Location = new Point(686, 413);
		button3.Name = "button3";
		button3.Size = new Size(97, 23);
		button3.TabIndex = 6;
		button3.Text = "Копировать";
		button3.UseVisualStyleBackColor = true;
		// 
		// textBox3
		// 
		textBox3.Location = new Point(12, 28);
		textBox3.Name = "textBox3";
		textBox3.Size = new Size(218, 23);
		textBox3.TabIndex = 8;
		textBox3.Text = "Новый документ 13.12.26 01:15";
		// 
		// label5
		// 
		label5.AutoSize = true;
		label5.Location = new Point(5, 117);
		label5.Name = "label5";
		label5.Size = new Size(53, 15);
		label5.TabIndex = 14;
		label5.Text = "Станция";
		// 
		// textBox4
		// 
		textBox4.Location = new Point(7, 135);
		textBox4.Name = "textBox4";
		textBox4.PlaceholderText = "Station XX-000";
		textBox4.Size = new Size(205, 23);
		textBox4.TabIndex = 15;
		// 
		// MainFormV1
		// 
		AutoScaleDimensions = new SizeF(7F, 15F);
		AutoScaleMode = AutoScaleMode.Font;
		ClientSize = new Size(796, 449);
		Controls.Add(textBox3);
		Controls.Add(button3);
		Controls.Add(toolStrip1);
		Controls.Add(groupBox1);
		Controls.Add(tabControl1);
		Icon = (Icon)resources.GetObject("$this.Icon");
		Name = "MainFormV1";
		Text = "NTDocuments";
		tabControl1.ResumeLayout(false);
		tabPage1.ResumeLayout(false);
		tabPage2.ResumeLayout(false);
		groupBox1.ResumeLayout(false);
		groupBox1.PerformLayout();
		toolStrip1.ResumeLayout(false);
		toolStrip1.PerformLayout();
		ResumeLayout(false);
		PerformLayout();
	}

	#endregion

	private TabControl tabControl1;
	private TabPage tabPage1;
	private RichTextBox richTextBox1;
	private TabPage tabPage2;
	private RichTextBox richTextBox2;
	private TextBox textBox1;
	private Label label1;
	private GroupBox groupBox1;
	private Label label3;
	private TextBox textBox2;
	private Label label2;
	private Button button2;
	private Button button1;
	private ToolStrip toolStrip1;
	private ToolStripDropDownButton toolStripDropDownButton1;
	private Button button3;
	private MaskedTextBox maskedTextBox2;
	private Label label4;
	private ToolStripMenuItem соToolStripMenuItem;
	private ToolStripMenuItem открытьToolStripMenuItem;
	private ToolStripMenuItem экспортToolStripMenuItem;
	private ToolStripMenuItem копироватьВБуферОбменаToolStripMenuItem;
	private ToolStripMenuItem сохранитьКакToolStripMenuItem;
	private ToolStripMenuItem сохранитьВАрхивToolStripMenuItem;
	private TextBox textBox3;
	private MaskedTextBox maskedTextBox1;
	private TextBox textBox4;
	private Label label5;
}
