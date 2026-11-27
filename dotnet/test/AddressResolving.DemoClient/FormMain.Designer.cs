
namespace System.Data.Fuse.WinFormsDemo {

  partial class FormMain {

    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing) {
      if (disposing && (components != null)) {
        components.Dispose();
      }
      base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent() {
      ExpressionTree expressionTree2 = new ExpressionTree();
      ComponentModel.ComponentResourceManager resources = new ComponentModel.ComponentResourceManager(typeof(FormMain));
      _FuseTable = new FuseTable();
      tabControl1 = new System.Windows.Forms.TabControl();
      tabPage1 = new System.Windows.Forms.TabPage();
      tabPage2 = new System.Windows.Forms.TabPage();
      label1 = new System.Windows.Forms.Label();
      textBox1 = new System.Windows.Forms.TextBox();
      button1 = new System.Windows.Forms.Button();
      button2 = new System.Windows.Forms.Button();
      button3 = new System.Windows.Forms.Button();
      button4 = new System.Windows.Forms.Button();
      button5 = new System.Windows.Forms.Button();
      tabControl1.SuspendLayout();
      tabPage1.SuspendLayout();
      tabPage2.SuspendLayout();
      this.SuspendLayout();
      // 
      // _FuseTable
      // 
      _FuseTable.Anchor = Windows.Forms.AnchorStyles.Top | Windows.Forms.AnchorStyles.Bottom | Windows.Forms.AnchorStyles.Left | Windows.Forms.AnchorStyles.Right;
      _FuseTable.AutoSize = true;
      _FuseTable.EntitySchema = null;
      expressionTree2.MatchAll = true;
      expressionTree2.Negate = false;
      expressionTree2.SubTree = null;
      _FuseTable.ExpressionTree = expressionTree2;
      _FuseTable.Limit = 100;
      _FuseTable.Location = new System.Drawing.Point(6, 59);
      _FuseTable.Name = "_FuseTable";
      _FuseTable.Size = new System.Drawing.Size(560, 488);
      _FuseTable.Skip = 0;
      _FuseTable.SortedBy = null;
      _FuseTable.TabIndex = 0;
      // 
      // tabControl1
      // 
      tabControl1.Controls.Add(tabPage1);
      tabControl1.Controls.Add(tabPage2);
      tabControl1.Location = new System.Drawing.Point(12, 12);
      tabControl1.Name = "tabControl1";
      tabControl1.SelectedIndex = 0;
      tabControl1.Size = new System.Drawing.Size(657, 622);
      tabControl1.TabIndex = 1;
      // 
      // tabPage1
      // 
      tabPage1.Controls.Add(button1);
      tabPage1.Controls.Add(textBox1);
      tabPage1.Controls.Add(label1);
      tabPage1.Controls.Add(_FuseTable);
      tabPage1.Location = new System.Drawing.Point(4, 24);
      tabPage1.Name = "tabPage1";
      tabPage1.Padding = new System.Windows.Forms.Padding(3);
      tabPage1.Size = new System.Drawing.Size(649, 594);
      tabPage1.TabIndex = 0;
      tabPage1.Text = "Catalog";
      tabPage1.UseVisualStyleBackColor = true;
      // 
      // tabPage2
      // 
      tabPage2.Controls.Add(button5);
      tabPage2.Controls.Add(button4);
      tabPage2.Controls.Add(button3);
      tabPage2.Controls.Add(button2);
      tabPage2.Location = new System.Drawing.Point(4, 24);
      tabPage2.Name = "tabPage2";
      tabPage2.Padding = new System.Windows.Forms.Padding(3);
      tabPage2.Size = new System.Drawing.Size(649, 594);
      tabPage2.TabIndex = 1;
      tabPage2.Text = "Resolving Test";
      tabPage2.UseVisualStyleBackColor = true;
      // 
      // label1
      // 
      label1.AutoSize = true;
      label1.Location = new System.Drawing.Point(6, 3);
      label1.Name = "label1";
      label1.Size = new System.Drawing.Size(253, 15);
      label1.TabIndex = 1;
      label1.Text = "Registry-Url (FUSE-Repository) for Managment";
      // 
      // textBox1
      // 
      textBox1.Location = new System.Drawing.Point(16, 21);
      textBox1.Name = "textBox1";
      textBox1.Size = new System.Drawing.Size(439, 23);
      textBox1.TabIndex = 2;
      // 
      // button1
      // 
      button1.Location = new System.Drawing.Point(483, 21);
      button1.Name = "button1";
      button1.Size = new System.Drawing.Size(127, 35);
      button1.TabIndex = 3;
      button1.Text = "Connect";
      button1.UseVisualStyleBackColor = true;
      // 
      // button2
      // 
      button2.Location = new System.Drawing.Point(348, 67);
      button2.Name = "button2";
      button2.Size = new System.Drawing.Size(179, 47);
      button2.TabIndex = 0;
      button2.Text = "ResolveUrl from CatalogService";
      button2.UseVisualStyleBackColor = true;
      // 
      // button3
      // 
      button3.Location = new System.Drawing.Point(348, 400);
      button3.Name = "button3";
      button3.Size = new System.Drawing.Size(179, 47);
      button3.TabIndex = 0;
      button3.Text = "Load Endpoint SelfInfo";
      button3.UseVisualStyleBackColor = true;
      // 
      // button4
      // 
      button4.Location = new System.Drawing.Point(254, 468);
      button4.Name = "button4";
      button4.Size = new System.Drawing.Size(179, 47);
      button4.TabIndex = 0;
      button4.Text = "Discover EndpointIndex";
      button4.UseVisualStyleBackColor = true;
      // 
      // button5
      // 
      button5.Location = new System.Drawing.Point(445, 468);
      button5.Name = "button5";
      button5.Size = new System.Drawing.Size(90, 47);
      button5.TabIndex = 0;
      button5.Text = "Iniitte Subscription";
      button5.UseVisualStyleBackColor = true;
      // 
      // FormMain
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
      this.AutoScaleMode = Windows.Forms.AutoScaleMode.Font;
      this.ClientSize = new System.Drawing.Size(681, 646);
      this.Controls.Add(tabControl1);
      this.Icon = (Drawing.Icon)resources.GetObject("$this.Icon");
      this.Name = "FormMain";
      this.StartPosition = Windows.Forms.FormStartPosition.CenterScreen;
      this.Text = "AddressResolving Demo (by Smart Standards)";
      tabControl1.ResumeLayout(false);
      tabPage1.ResumeLayout(false);
      tabPage1.PerformLayout();
      tabPage2.ResumeLayout(false);
      this.ResumeLayout(false);
    }

    #endregion

    private System.Data.Fuse.FuseTable _FuseTable;
    private Windows.Forms.TabControl tabControl1;
    private Windows.Forms.TabPage tabPage1;
    private Windows.Forms.TextBox textBox1;
    private Windows.Forms.Label label1;
    private Windows.Forms.TabPage tabPage2;
    private Windows.Forms.Button button1;
    private Windows.Forms.Button button4;
    private Windows.Forms.Button button3;
    private Windows.Forms.Button button2;
    private Windows.Forms.Button button5;
  }
}

