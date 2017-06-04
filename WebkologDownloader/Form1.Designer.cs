namespace WebkologDownloader
{
    partial class Form1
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.sbtnMoveUp = new System.Windows.Forms.ToolStripButton();
            this.toolStripMenuItemColumns = new System.Windows.Forms.ToolStripMenuItem();
            this.sbtnMoveDown = new System.Windows.Forms.ToolStripButton();
            this.sbtnMoveFirst = new System.Windows.Forms.ToolStripButton();
            this.sbtnMoveLast = new System.Windows.Forms.ToolStripButton();
            this.sbtnStartDownload = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.sbtnPauseDownload = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.sbtnStopDownload = new System.Windows.Forms.ToolStripButton();
            this.sbtnAddURL = new System.Windows.Forms.ToolStripButton();
            this.toolStripProgressBar = new System.Windows.Forms.ToolStripProgressBar();
            this.sbtnAddURLfromCopyboard = new System.Windows.Forms.ToolStripButton();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.toolStripStatusLabelStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.headerMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.listViewFiles = new System.Windows.Forms.ListView();
            this.regularListViewMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolStripMenuItemEdit = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItemRemove = new System.Windows.Forms.ToolStripMenuItem();
            this.removeAllToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripStatusLabelFiles = new System.Windows.Forms.ToolStripStatusLabel();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.saveToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aboutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripSeparator();
            this.openToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem4 = new System.Windows.Forms.ToolStripSeparator();
            this.addFromCopyboardToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.addLinkToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.optionsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.columnsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripSeparator();
            this.languagesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.englishToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.supportToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.checkForUpdatesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.documentationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem3 = new System.Windows.Forms.ToolStripSeparator();
            this.helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.topMenu = new System.Windows.Forms.MenuStrip();
            this.headerMenu.SuspendLayout();
            this.regularListViewMenu.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.topMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // sbtnMoveUp
            // 
            this.sbtnMoveUp.BackColor = System.Drawing.SystemColors.Control;
            this.sbtnMoveUp.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.sbtnMoveUp.Image = ((System.Drawing.Image)(resources.GetObject("sbtnMoveUp.Image")));
            this.sbtnMoveUp.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.sbtnMoveUp.Margin = new System.Windows.Forms.Padding(2);
            this.sbtnMoveUp.Name = "sbtnMoveUp";
            this.sbtnMoveUp.Size = new System.Drawing.Size(23, 20);
            this.sbtnMoveUp.Text = "Move up";
            this.sbtnMoveUp.Click += new System.EventHandler(this.sbtnMoveUp_Click);
            // 
            // toolStripMenuItemColumns
            // 
            this.toolStripMenuItemColumns.Name = "toolStripMenuItemColumns";
            this.toolStripMenuItemColumns.Size = new System.Drawing.Size(180, 22);
            this.toolStripMenuItemColumns.Text = "toolStripMenuItem3";
            // 
            // sbtnMoveDown
            // 
            this.sbtnMoveDown.BackColor = System.Drawing.SystemColors.Control;
            this.sbtnMoveDown.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.sbtnMoveDown.Image = ((System.Drawing.Image)(resources.GetObject("sbtnMoveDown.Image")));
            this.sbtnMoveDown.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.sbtnMoveDown.Margin = new System.Windows.Forms.Padding(2);
            this.sbtnMoveDown.Name = "sbtnMoveDown";
            this.sbtnMoveDown.Size = new System.Drawing.Size(23, 20);
            this.sbtnMoveDown.Text = "Move down";
            this.sbtnMoveDown.Click += new System.EventHandler(this.sbtnMoveDown_Click);
            // 
            // sbtnMoveFirst
            // 
            this.sbtnMoveFirst.BackColor = System.Drawing.SystemColors.Control;
            this.sbtnMoveFirst.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.sbtnMoveFirst.Image = ((System.Drawing.Image)(resources.GetObject("sbtnMoveFirst.Image")));
            this.sbtnMoveFirst.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.sbtnMoveFirst.Margin = new System.Windows.Forms.Padding(2);
            this.sbtnMoveFirst.Name = "sbtnMoveFirst";
            this.sbtnMoveFirst.Size = new System.Drawing.Size(23, 20);
            this.sbtnMoveFirst.Text = "Move to first";
            this.sbtnMoveFirst.Click += new System.EventHandler(this.sbtnMoveFirst_Click);
            // 
            // sbtnMoveLast
            // 
            this.sbtnMoveLast.BackColor = System.Drawing.SystemColors.Control;
            this.sbtnMoveLast.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.sbtnMoveLast.Image = ((System.Drawing.Image)(resources.GetObject("sbtnMoveLast.Image")));
            this.sbtnMoveLast.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.sbtnMoveLast.Margin = new System.Windows.Forms.Padding(2);
            this.sbtnMoveLast.Name = "sbtnMoveLast";
            this.sbtnMoveLast.Size = new System.Drawing.Size(23, 20);
            this.sbtnMoveLast.Text = "Move to last";
            this.sbtnMoveLast.Click += new System.EventHandler(this.sbtnMoveLast_Click);
            // 
            // sbtnStartDownload
            // 
            this.sbtnStartDownload.BackColor = System.Drawing.SystemColors.Control;
            this.sbtnStartDownload.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.sbtnStartDownload.Image = ((System.Drawing.Image)(resources.GetObject("sbtnStartDownload.Image")));
            this.sbtnStartDownload.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.sbtnStartDownload.Margin = new System.Windows.Forms.Padding(2);
            this.sbtnStartDownload.Name = "sbtnStartDownload";
            this.sbtnStartDownload.Size = new System.Drawing.Size(23, 20);
            this.sbtnStartDownload.Text = "Start Download";
            this.sbtnStartDownload.Click += new System.EventHandler(this.sbtnStartDownload_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 24);
            // 
            // sbtnPauseDownload
            // 
            this.sbtnPauseDownload.BackColor = System.Drawing.SystemColors.Control;
            this.sbtnPauseDownload.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.sbtnPauseDownload.Image = ((System.Drawing.Image)(resources.GetObject("sbtnPauseDownload.Image")));
            this.sbtnPauseDownload.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.sbtnPauseDownload.Margin = new System.Windows.Forms.Padding(2);
            this.sbtnPauseDownload.Name = "sbtnPauseDownload";
            this.sbtnPauseDownload.Size = new System.Drawing.Size(23, 20);
            this.sbtnPauseDownload.Text = "Pause";
            this.sbtnPauseDownload.Click += new System.EventHandler(this.sbtnPauseDownload_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 24);
            // 
            // sbtnStopDownload
            // 
            this.sbtnStopDownload.BackColor = System.Drawing.SystemColors.Control;
            this.sbtnStopDownload.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.sbtnStopDownload.Image = ((System.Drawing.Image)(resources.GetObject("sbtnStopDownload.Image")));
            this.sbtnStopDownload.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.sbtnStopDownload.Margin = new System.Windows.Forms.Padding(2);
            this.sbtnStopDownload.Name = "sbtnStopDownload";
            this.sbtnStopDownload.Size = new System.Drawing.Size(23, 20);
            this.sbtnStopDownload.Text = "Stop";
            this.sbtnStopDownload.Click += new System.EventHandler(this.sbtnStopDownload_Click);
            // 
            // sbtnAddURL
            // 
            this.sbtnAddURL.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.sbtnAddURL.Image = ((System.Drawing.Image)(resources.GetObject("sbtnAddURL.Image")));
            this.sbtnAddURL.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.sbtnAddURL.Name = "sbtnAddURL";
            this.sbtnAddURL.Size = new System.Drawing.Size(23, 21);
            this.sbtnAddURL.Text = "Add URL";
            this.sbtnAddURL.Click += new System.EventHandler(this.sbtnAddURL_Click);
            // 
            // toolStripProgressBar
            // 
            this.toolStripProgressBar.Name = "toolStripProgressBar";
            this.toolStripProgressBar.Size = new System.Drawing.Size(100, 16);
            // 
            // sbtnAddURLfromCopyboard
            // 
            this.sbtnAddURLfromCopyboard.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.sbtnAddURLfromCopyboard.Image = ((System.Drawing.Image)(resources.GetObject("sbtnAddURLfromCopyboard.Image")));
            this.sbtnAddURLfromCopyboard.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.sbtnAddURLfromCopyboard.Name = "sbtnAddURLfromCopyboard";
            this.sbtnAddURLfromCopyboard.Size = new System.Drawing.Size(23, 21);
            this.sbtnAddURLfromCopyboard.Text = "Add URL from copyboard";
            this.sbtnAddURLfromCopyboard.Click += new System.EventHandler(this.sbtnAddURLfromCopyboard_Click);
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "sort_incr.png");
            this.imageList1.Images.SetKeyName(1, "sort_decrease.png");
            this.imageList1.Images.SetKeyName(2, "blank.png");
            // 
            // toolStripStatusLabelStatus
            // 
            this.toolStripStatusLabelStatus.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripStatusLabelStatus.Name = "toolStripStatusLabelStatus";
            this.toolStripStatusLabelStatus.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.toolStripStatusLabelStatus.Size = new System.Drawing.Size(625, 17);
            this.toolStripStatusLabelStatus.Spring = true;
            this.toolStripStatusLabelStatus.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // headerMenu
            // 
            this.headerMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItemColumns});
            this.headerMenu.Name = "headerMenu";
            this.headerMenu.Size = new System.Drawing.Size(181, 26);
            // 
            // listViewFiles
            // 
            this.listViewFiles.AllowColumnReorder = true;
            this.listViewFiles.ContextMenuStrip = this.regularListViewMenu;
            this.listViewFiles.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listViewFiles.FullRowSelect = true;
            this.listViewFiles.GridLines = true;
            this.listViewFiles.Location = new System.Drawing.Point(0, 52);
            this.listViewFiles.Name = "listViewFiles";
            this.listViewFiles.Size = new System.Drawing.Size(784, 487);
            this.listViewFiles.TabIndex = 7;
            this.listViewFiles.UseCompatibleStateImageBehavior = false;
            this.listViewFiles.View = System.Windows.Forms.View.Details;
            this.listViewFiles.ColumnClick += new System.Windows.Forms.ColumnClickEventHandler(this.listViewFiles_ColumnClick);
            this.listViewFiles.ColumnWidthChanging += new System.Windows.Forms.ColumnWidthChangingEventHandler(this.listViewFiles_ColumnWidthChanging);
            // 
            // regularListViewMenu
            // 
            this.regularListViewMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItemEdit,
            this.toolStripMenuItemRemove,
            this.removeAllToolStripMenuItem});
            this.regularListViewMenu.Name = "regularListViewMenu";
            this.regularListViewMenu.Size = new System.Drawing.Size(135, 70);
            // 
            // toolStripMenuItemEdit
            // 
            this.toolStripMenuItemEdit.Name = "toolStripMenuItemEdit";
            this.toolStripMenuItemEdit.Size = new System.Drawing.Size(134, 22);
            this.toolStripMenuItemEdit.Text = "Edit";
            this.toolStripMenuItemEdit.Click += new System.EventHandler(this.toolStripMenuItemEdit_Click);
            // 
            // toolStripMenuItemRemove
            // 
            this.toolStripMenuItemRemove.Name = "toolStripMenuItemRemove";
            this.toolStripMenuItemRemove.Size = new System.Drawing.Size(134, 22);
            this.toolStripMenuItemRemove.Text = "Remove";
            this.toolStripMenuItemRemove.Click += new System.EventHandler(this.toolStripMenuItemRemove_Click);
            // 
            // removeAllToolStripMenuItem
            // 
            this.removeAllToolStripMenuItem.Name = "removeAllToolStripMenuItem";
            this.removeAllToolStripMenuItem.Size = new System.Drawing.Size(134, 22);
            this.removeAllToolStripMenuItem.Text = "Remove All";
            this.removeAllToolStripMenuItem.Click += new System.EventHandler(this.removeAllToolStripMenuItem_Click);
            // 
            // toolStripStatusLabelFiles
            // 
            this.toolStripStatusLabelFiles.Name = "toolStripStatusLabelFiles";
            this.toolStripStatusLabelFiles.Size = new System.Drawing.Size(42, 17);
            this.toolStripStatusLabelFiles.Text = "Files: 0";
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabelFiles,
            this.toolStripStatusLabelStatus,
            this.toolStripProgressBar});
            this.statusStrip1.Location = new System.Drawing.Point(0, 539);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(784, 22);
            this.statusStrip1.TabIndex = 8;
            this.statusStrip1.Text = "statusStrip2";
            // 
            // toolStrip1
            // 
            this.toolStrip1.BackColor = System.Drawing.SystemColors.Control;
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.sbtnStartDownload,
            this.sbtnPauseDownload,
            this.sbtnStopDownload,
            this.toolStripSeparator1,
            this.sbtnMoveFirst,
            this.sbtnMoveUp,
            this.sbtnMoveDown,
            this.sbtnMoveLast,
            this.toolStripSeparator2,
            this.sbtnAddURL,
            this.sbtnAddURLfromCopyboard});
            this.toolStrip1.Location = new System.Drawing.Point(0, 24);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Padding = new System.Windows.Forms.Padding(2);
            this.toolStrip1.Size = new System.Drawing.Size(784, 28);
            this.toolStrip1.TabIndex = 6;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // saveToolStripMenuItem
            // 
            this.saveToolStripMenuItem.Name = "saveToolStripMenuItem";
            this.saveToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S)));
            this.saveToolStripMenuItem.Size = new System.Drawing.Size(213, 22);
            this.saveToolStripMenuItem.Text = "&Save";
            this.saveToolStripMenuItem.Click += new System.EventHandler(this.saveToolStripMenuItem_Click);
            // 
            // aboutToolStripMenuItem
            // 
            this.aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            this.aboutToolStripMenuItem.Size = new System.Drawing.Size(170, 22);
            this.aboutToolStripMenuItem.Text = "About...";
            this.aboutToolStripMenuItem.Click += new System.EventHandler(this.aboutToolStripMenuItem_Click);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(210, 6);
            // 
            // openToolStripMenuItem
            // 
            this.openToolStripMenuItem.Name = "openToolStripMenuItem";
            this.openToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.O)));
            this.openToolStripMenuItem.Size = new System.Drawing.Size(213, 22);
            this.openToolStripMenuItem.Text = "&Open";
            this.openToolStripMenuItem.Click += new System.EventHandler(this.openToolStripMenuItem_Click);
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.F14)));
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(213, 22);
            this.exitToolStripMenuItem.Text = "E&xit";
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.exitToolStripMenuItem_Click);
            // 
            // toolStripMenuItem4
            // 
            this.toolStripMenuItem4.Name = "toolStripMenuItem4";
            this.toolStripMenuItem4.Size = new System.Drawing.Size(210, 6);
            // 
            // addFromCopyboardToolStripMenuItem
            // 
            this.addFromCopyboardToolStripMenuItem.Name = "addFromCopyboardToolStripMenuItem";
            this.addFromCopyboardToolStripMenuItem.Size = new System.Drawing.Size(213, 22);
            this.addFromCopyboardToolStripMenuItem.Text = "Add URL From Copyboard";
            this.addFromCopyboardToolStripMenuItem.Click += new System.EventHandler(this.addFromCopyboardToolStripMenuItem_Click);
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.addLinkToolStripMenuItem,
            this.addFromCopyboardToolStripMenuItem,
            this.toolStripMenuItem4,
            this.openToolStripMenuItem,
            this.saveToolStripMenuItem,
            this.toolStripMenuItem1,
            this.exitToolStripMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(37, 20);
            this.fileToolStripMenuItem.Text = "&File";
            // 
            // addLinkToolStripMenuItem
            // 
            this.addLinkToolStripMenuItem.Name = "addLinkToolStripMenuItem";
            this.addLinkToolStripMenuItem.Size = new System.Drawing.Size(213, 22);
            this.addLinkToolStripMenuItem.Text = "Add URL";
            this.addLinkToolStripMenuItem.Click += new System.EventHandler(this.addLinkToolStripMenuItem_Click);
            // 
            // toolsToolStripMenuItem
            // 
            this.toolsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.optionsToolStripMenuItem,
            this.columnsToolStripMenuItem,
            this.toolStripMenuItem2,
            this.languagesToolStripMenuItem});
            this.toolsToolStripMenuItem.Name = "toolsToolStripMenuItem";
            this.toolsToolStripMenuItem.Size = new System.Drawing.Size(41, 20);
            this.toolsToolStripMenuItem.Text = "Tool";
            // 
            // optionsToolStripMenuItem
            // 
            this.optionsToolStripMenuItem.Name = "optionsToolStripMenuItem";
            this.optionsToolStripMenuItem.Size = new System.Drawing.Size(131, 22);
            this.optionsToolStripMenuItem.Text = "Options";
            this.optionsToolStripMenuItem.Click += new System.EventHandler(this.optionsToolStripMenuItem_Click);
            // 
            // columnsToolStripMenuItem
            // 
            this.columnsToolStripMenuItem.Name = "columnsToolStripMenuItem";
            this.columnsToolStripMenuItem.Size = new System.Drawing.Size(131, 22);
            this.columnsToolStripMenuItem.Text = "Columns...";
            this.columnsToolStripMenuItem.Click += new System.EventHandler(this.columnsToolStripMenuItem_Click);
            // 
            // toolStripMenuItem2
            // 
            this.toolStripMenuItem2.Name = "toolStripMenuItem2";
            this.toolStripMenuItem2.Size = new System.Drawing.Size(128, 6);
            // 
            // languagesToolStripMenuItem
            // 
            this.languagesToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.englishToolStripMenuItem});
            this.languagesToolStripMenuItem.Name = "languagesToolStripMenuItem";
            this.languagesToolStripMenuItem.Size = new System.Drawing.Size(131, 22);
            this.languagesToolStripMenuItem.Text = "Languages";
            // 
            // englishToolStripMenuItem
            // 
            this.englishToolStripMenuItem.Name = "englishToolStripMenuItem";
            this.englishToolStripMenuItem.Size = new System.Drawing.Size(112, 22);
            this.englishToolStripMenuItem.Text = "English";
            this.englishToolStripMenuItem.Click += new System.EventHandler(this.englishToolStripMenuItem_Click);
            // 
            // supportToolStripMenuItem
            // 
            this.supportToolStripMenuItem.Name = "supportToolStripMenuItem";
            this.supportToolStripMenuItem.Size = new System.Drawing.Size(170, 22);
            this.supportToolStripMenuItem.Text = "Support";
            this.supportToolStripMenuItem.Click += new System.EventHandler(this.supportToolStripMenuItem_Click);
            // 
            // checkForUpdatesToolStripMenuItem
            // 
            this.checkForUpdatesToolStripMenuItem.Name = "checkForUpdatesToolStripMenuItem";
            this.checkForUpdatesToolStripMenuItem.Size = new System.Drawing.Size(170, 22);
            this.checkForUpdatesToolStripMenuItem.Text = "Check for updates";
            this.checkForUpdatesToolStripMenuItem.Click += new System.EventHandler(this.checkForUpdatesToolStripMenuItem_Click);
            // 
            // documentationToolStripMenuItem
            // 
            this.documentationToolStripMenuItem.Name = "documentationToolStripMenuItem";
            this.documentationToolStripMenuItem.Size = new System.Drawing.Size(170, 22);
            this.documentationToolStripMenuItem.Text = "Documentation";
            this.documentationToolStripMenuItem.Click += new System.EventHandler(this.documentationToolStripMenuItem_Click);
            // 
            // toolStripMenuItem3
            // 
            this.toolStripMenuItem3.Name = "toolStripMenuItem3";
            this.toolStripMenuItem3.Size = new System.Drawing.Size(167, 6);
            // 
            // helpToolStripMenuItem
            // 
            this.helpToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.documentationToolStripMenuItem,
            this.supportToolStripMenuItem,
            this.checkForUpdatesToolStripMenuItem,
            this.toolStripMenuItem3,
            this.aboutToolStripMenuItem});
            this.helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            this.helpToolStripMenuItem.Size = new System.Drawing.Size(44, 20);
            this.helpToolStripMenuItem.Text = "Help";
            // 
            // topMenu
            // 
            this.topMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.toolsToolStripMenuItem,
            this.helpToolStripMenuItem});
            this.topMenu.Location = new System.Drawing.Point(0, 0);
            this.topMenu.Name = "topMenu";
            this.topMenu.Size = new System.Drawing.Size(784, 24);
            this.topMenu.TabIndex = 5;
            this.topMenu.Text = "menuStrip1";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 561);
            this.Controls.Add(this.listViewFiles);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.topMenu);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(800, 600);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Webkolog Downloader";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.headerMenu.ResumeLayout(false);
            this.regularListViewMenu.ResumeLayout(false);
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.topMenu.ResumeLayout(false);
            this.topMenu.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStripButton sbtnMoveUp;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemColumns;
        private System.Windows.Forms.ToolStripButton sbtnMoveDown;
        private System.Windows.Forms.ToolStripButton sbtnMoveFirst;
        private System.Windows.Forms.ToolStripButton sbtnMoveLast;
        private System.Windows.Forms.ToolStripButton sbtnStartDownload;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripButton sbtnPauseDownload;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripButton sbtnStopDownload;
        private System.Windows.Forms.ToolStripButton sbtnAddURL;
        internal System.Windows.Forms.ToolStripProgressBar toolStripProgressBar;
        private System.Windows.Forms.ToolStripButton sbtnAddURLfromCopyboard;
        private System.Windows.Forms.ImageList imageList1;
        internal System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabelStatus;
        private System.Windows.Forms.ContextMenuStrip headerMenu;
        internal System.Windows.Forms.ListView listViewFiles;
        private System.Windows.Forms.ContextMenuStrip regularListViewMenu;
        internal System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabelFiles;
        internal System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripMenuItem saveToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aboutToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem openToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem4;
        private System.Windows.Forms.ToolStripMenuItem addFromCopyboardToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem addLinkToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem toolsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem optionsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem columnsToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem languagesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem englishToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem supportToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem checkForUpdatesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem documentationToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem3;
        private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem;
        private System.Windows.Forms.MenuStrip topMenu;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemRemove;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemEdit;
        private System.Windows.Forms.ToolStripMenuItem removeAllToolStripMenuItem;
    }
}

