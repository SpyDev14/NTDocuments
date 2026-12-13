namespace NTDocuments.WF;

partial class AboutCodificationForm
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AboutCodificationForm));
		linkToWikiLabel = new LinkLabel();
		richTextBox1 = new RichTextBox();
		richTextBox2 = new RichTextBox();
		SuspendLayout();
		// 
		// linkToWikiLabel
		// 
		linkToWikiLabel.AutoSize = true;
		linkToWikiLabel.LinkBehavior = LinkBehavior.HoverUnderline;
		linkToWikiLabel.Location = new Point(11, 217);
		linkToWikiLabel.Name = "linkToWikiLabel";
		linkToWikiLabel.Size = new Size(142, 15);
		linkToWikiLabel.TabIndex = 0;
		linkToWikiLabel.TabStop = true;
		linkToWikiLabel.Text = "Смотреть на Corvax Wiki";
		// 
		// richTextBox1
		// 
		richTextBox1.BorderStyle = BorderStyle.None;
		richTextBox1.Dock = DockStyle.Right;
		richTextBox1.Location = new Point(265, 6);
		richTextBox1.Name = "richTextBox1";
		richTextBox1.ReadOnly = true;
		richTextBox1.Size = new Size(396, 240);
		richTextBox1.TabIndex = 1;
		richTextBox1.Text = resources.GetString("richTextBox1.Text");
		// 
		// richTextBox2
		// 
		richTextBox2.BorderStyle = BorderStyle.None;
		richTextBox2.Location = new Point(11, 6);
		richTextBox2.Name = "richTextBox2";
		richTextBox2.ReadOnly = true;
		richTextBox2.Size = new Size(248, 208);
		richTextBox2.TabIndex = 2;
		richTextBox2.Text = resources.GetString("richTextBox2.Text");
		// 
		// AboutCodificationForm
		// 
		AutoScaleDimensions = new SizeF(7F, 15F);
		AutoScaleMode = AutoScaleMode.Font;
		ClientSize = new Size(661, 246);
		Controls.Add(richTextBox2);
		Controls.Add(richTextBox1);
		Controls.Add(linkToWikiLabel);
		FormBorderStyle = FormBorderStyle.FixedDialog;
		Icon = (Icon)resources.GetObject("$this.Icon");
		MaximizeBox = false;
		MinimizeBox = false;
		Name = "AboutCodificationForm";
		Padding = new Padding(0, 6, 0, 0);
		StartPosition = FormStartPosition.CenterParent;
		Text = "Справка по кодификации";
		ResumeLayout(false);
		PerformLayout();
	}

	#endregion

	private RichTextBox richTextBox1;
	private RichTextBox richTextBox2;
	private LinkLabel linkToWikiLabel;
}