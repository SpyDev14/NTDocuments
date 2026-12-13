namespace NTDocuments.WF;

partial class FindAndReplaceForm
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
		Label label1;
		replaceByLabel = new Label();
		textBox1 = new TextBox();
		findNextbutton = new Button();
		textBox2 = new TextBox();
		replaceCurrentOrNextButton = new Button();
		replaceAllbutton = new Button();
		exitButton = new Button();
		allWordCheckBox = new CheckBox();
		caseSensivityCheckBox = new CheckBox();
		groupBox1 = new GroupBox();
		aboveDirectionRadioButton = new RadioButton();
		belovDirectionRadioButton = new RadioButton();
		label1 = new Label();
		groupBox1.SuspendLayout();
		SuspendLayout();
		// 
		// label1
		// 
		label1.Location = new Point(7, 10);
		label1.Name = "label1";
		label1.Size = new Size(35, 23);
		label1.TabIndex = 0;
		label1.Text = "Что:";
		label1.TextAlign = ContentAlignment.MiddleLeft;
		// 
		// replaceByLabel
		// 
		replaceByLabel.Location = new Point(7, 39);
		replaceByLabel.Name = "replaceByLabel";
		replaceByLabel.Size = new Size(35, 23);
		replaceByLabel.TabIndex = 1;
		replaceByLabel.Text = "Чем:";
		replaceByLabel.TextAlign = ContentAlignment.MiddleLeft;
		// 
		// textBox1
		// 
		textBox1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
		textBox1.Location = new Point(45, 10);
		textBox1.Name = "textBox1";
		textBox1.Size = new Size(296, 23);
		textBox1.TabIndex = 2;
		// 
		// findNextbutton
		// 
		findNextbutton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		findNextbutton.Enabled = false;
		findNextbutton.Location = new Point(347, 10);
		findNextbutton.Name = "findNextbutton";
		findNextbutton.Size = new Size(100, 23);
		findNextbutton.TabIndex = 3;
		findNextbutton.Text = "Найти далее";
		findNextbutton.UseVisualStyleBackColor = true;
		// 
		// textBox2
		// 
		textBox2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
		textBox2.Location = new Point(45, 39);
		textBox2.Name = "textBox2";
		textBox2.Size = new Size(296, 23);
		textBox2.TabIndex = 4;
		// 
		// replaceCurrentOrNextButton
		// 
		replaceCurrentOrNextButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		replaceCurrentOrNextButton.Enabled = false;
		replaceCurrentOrNextButton.Location = new Point(347, 39);
		replaceCurrentOrNextButton.Name = "replaceCurrentOrNextButton";
		replaceCurrentOrNextButton.Size = new Size(100, 23);
		replaceCurrentOrNextButton.TabIndex = 5;
		replaceCurrentOrNextButton.Text = "Заменить";
		replaceCurrentOrNextButton.UseVisualStyleBackColor = true;
		// 
		// replaceAllbutton
		// 
		replaceAllbutton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		replaceAllbutton.Enabled = false;
		replaceAllbutton.Location = new Point(347, 68);
		replaceAllbutton.Name = "replaceAllbutton";
		replaceAllbutton.Size = new Size(100, 23);
		replaceAllbutton.TabIndex = 6;
		replaceAllbutton.Text = "Заменить всё";
		replaceAllbutton.UseVisualStyleBackColor = true;
		// 
		// exitButton
		// 
		exitButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		exitButton.Location = new Point(347, 97);
		exitButton.Name = "exitButton";
		exitButton.Size = new Size(100, 23);
		exitButton.TabIndex = 7;
		exitButton.Text = "Отмена";
		exitButton.UseVisualStyleBackColor = true;
		// 
		// allWordCheckBox
		// 
		allWordCheckBox.AutoSize = true;
		allWordCheckBox.Location = new Point(12, 72);
		allWordCheckBox.Name = "allWordCheckBox";
		allWordCheckBox.Size = new Size(113, 19);
		allWordCheckBox.TabIndex = 8;
		allWordCheckBox.Text = "Слово целиком";
		allWordCheckBox.UseVisualStyleBackColor = true;
		// 
		// caseSensivityCheckBox
		// 
		caseSensivityCheckBox.AutoSize = true;
		caseSensivityCheckBox.Location = new Point(12, 101);
		caseSensivityCheckBox.Name = "caseSensivityCheckBox";
		caseSensivityCheckBox.Size = new Size(129, 19);
		caseSensivityCheckBox.TabIndex = 9;
		caseSensivityCheckBox.Text = "С учётом регистра";
		caseSensivityCheckBox.UseVisualStyleBackColor = true;
		// 
		// groupBox1
		// 
		groupBox1.Controls.Add(belovDirectionRadioButton);
		groupBox1.Controls.Add(aboveDirectionRadioButton);
		groupBox1.Location = new Point(209, 72);
		groupBox1.Name = "groupBox1";
		groupBox1.Size = new Size(132, 48);
		groupBox1.TabIndex = 10;
		groupBox1.TabStop = false;
		groupBox1.Text = "Направление";
		// 
		// aboveDirectionRadioButton
		// 
		aboveDirectionRadioButton.AutoSize = true;
		aboveDirectionRadioButton.Location = new Point(6, 22);
		aboveDirectionRadioButton.Name = "aboveDirectionRadioButton";
		aboveDirectionRadioButton.Size = new Size(58, 19);
		aboveDirectionRadioButton.TabIndex = 0;
		aboveDirectionRadioButton.Text = "Выше";
		aboveDirectionRadioButton.UseVisualStyleBackColor = true;
		// 
		// belovDirectionRadioButton
		// 
		belovDirectionRadioButton.AutoSize = true;
		belovDirectionRadioButton.Checked = true;
		belovDirectionRadioButton.Location = new Point(70, 22);
		belovDirectionRadioButton.Name = "belovDirectionRadioButton";
		belovDirectionRadioButton.Size = new Size(56, 19);
		belovDirectionRadioButton.TabIndex = 1;
		belovDirectionRadioButton.TabStop = true;
		belovDirectionRadioButton.Text = "Ниже";
		belovDirectionRadioButton.UseVisualStyleBackColor = true;
		// 
		// FindAndReplaceForm
		// 
		AcceptButton = replaceCurrentOrNextButton;
		AutoScaleDimensions = new SizeF(7F, 15F);
		AutoScaleMode = AutoScaleMode.Font;
		CancelButton = exitButton;
		ClientSize = new Size(455, 128);
		Controls.Add(groupBox1);
		Controls.Add(caseSensivityCheckBox);
		Controls.Add(allWordCheckBox);
		Controls.Add(exitButton);
		Controls.Add(replaceAllbutton);
		Controls.Add(replaceCurrentOrNextButton);
		Controls.Add(textBox2);
		Controls.Add(findNextbutton);
		Controls.Add(textBox1);
		Controls.Add(replaceByLabel);
		Controls.Add(label1);
		FormBorderStyle = FormBorderStyle.FixedDialog;
		MaximizeBox = false;
		MinimizeBox = false;
		Name = "FindAndReplaceForm";
		ShowIcon = false;
		StartPosition = FormStartPosition.CenterParent;
		Text = "Найти и заменить";
		TopMost = true;
		groupBox1.ResumeLayout(false);
		groupBox1.PerformLayout();
		ResumeLayout(false);
		PerformLayout();
	}

	#endregion

	private Label replaceByLabel;
	private TextBox textBox1;
	private Button findNextbutton;
	private TextBox textBox2;
	private Button replaceCurrentOrNextButton;
	private Button replaceAllbutton;
	private Button exitButton;
	private CheckBox allWordCheckBox;
	private CheckBox caseSensivityCheckBox;
	private GroupBox groupBox1;
	private RadioButton belovDirectionRadioButton;
	private RadioButton aboveDirectionRadioButton;
}