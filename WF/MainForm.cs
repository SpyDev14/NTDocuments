using NTDocuments.WF;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace NTDocuments;

public partial class MainForm : Form
{
	FindAndReplaceForm findAndReplaceForm = new();
	OpenTemplateForm openTemplateForm = new();

	public MainForm()
	{
		InitializeComponent();

		createToolStripMenuItem.Click += (_, _) => CreateNewFile();
		findAndReplaceToolStripMenuItem.Click += (_, _) => OpenFindAndReplaceForm();
	}

	void OpenFindAndReplaceForm()
	{
		findAndReplaceForm.Show();
	}

	void CreateNewFile()
	{
		openTemplateForm.Show();
	}
}
