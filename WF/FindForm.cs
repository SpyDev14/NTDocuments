using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace NTDocuments.WF;

public partial class FindForm : Form
{
	public FindForm()
	{
		InitializeComponent();
		exitButton.Click += (_, _) => Close();
	}
}
