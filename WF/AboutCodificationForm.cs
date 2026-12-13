using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace NTDocuments.WF;

public partial class AboutCodificationForm : Form
{
	public AboutCodificationForm()
	{
		InitializeComponent();
		linkToWikiLabel.LinkClicked += (s, _) => {
			if (s is not LinkLabel label)
				return;

			label.LinkVisited = true;
			Process.Start(new ProcessStartInfo
			{
				FileName = Constants.CorvaxWikiPaperworkUrl,
				UseShellExecute = true
			});
		};
	}
}
