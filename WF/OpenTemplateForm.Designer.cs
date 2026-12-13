namespace NTDocuments.WF;

partial class OpenTemplateForm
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
		GroupBox groupBox1;
		textBox1 = new TextBox();
		createButton = new Button();
		cancelButton = new Button();
		groupBox1 = new GroupBox();
		groupBox1.SuspendLayout();
		SuspendLayout();
		// 
		// groupBox1
		// 
		groupBox1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
		groupBox1.Controls.Add(textBox1);
		groupBox1.Location = new Point(12, 12);
		groupBox1.Name = "groupBox1";
		groupBox1.Size = new Size(424, 177);
		groupBox1.TabIndex = 0;
		groupBox1.TabStop = false;
		groupBox1.Text = "Шаблон";
		// 
		// textBox1
		// 
		textBox1.Location = new Point(6, 22);
		textBox1.Name = "textBox1";
		textBox1.PlaceholderText = "Поиск";
		textBox1.Size = new Size(157, 23);
		textBox1.TabIndex = 0;
		// 
		// createButton
		// 
		createButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
		createButton.Location = new Point(361, 197);
		createButton.Name = "createButton";
		createButton.Size = new Size(75, 23);
		createButton.TabIndex = 1;
		createButton.Text = "Создать";
		createButton.UseVisualStyleBackColor = true;
		// 
		// cancelButton
		// 
		cancelButton.Location = new Point(280, 197);
		cancelButton.Name = "cancelButton";
		cancelButton.Size = new Size(75, 23);
		cancelButton.TabIndex = 2;
		cancelButton.Text = "Отменить";
		cancelButton.UseVisualStyleBackColor = true;
		// 
		// OpenTemplateForm
		// 
		AutoScaleDimensions = new SizeF(7F, 15F);
		AutoScaleMode = AutoScaleMode.Font;
		ClientSize = new Size(448, 232);
		Controls.Add(cancelButton);
		Controls.Add(createButton);
		Controls.Add(groupBox1);
		Name = "OpenTemplateForm";
		Text = "Открыть шаблон";
		groupBox1.ResumeLayout(false);
		groupBox1.PerformLayout();
		ResumeLayout(false);
	}

	#endregion

	private TextBox textBox1;
	private Button createButton;
	private Button cancelButton;
}