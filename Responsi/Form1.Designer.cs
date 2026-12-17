namespace Responsi
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            lbl_selected = new Label();
            lbl_result = new Label();
            tb_name = new TextBox();
            tb_feature = new TextBox();
            tb_bugs = new TextBox();
            cb_project = new ComboBox();
            cb_kontrak = new ComboBox();
            bt_insert = new Button();
            bt_update = new Button();
            bt_delete = new Button();
            bt_clear = new Button();
            dg_display = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dg_display).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(147, 9);
            label1.Name = "label1";
            label1.Size = new Size(499, 32);
            label1.TabIndex = 0;
            label1.Text = "Developer Team Performance Tracker";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(49, 70);
            label2.Name = "label2";
            label2.Size = new Size(97, 15);
            label2.TabIndex = 1;
            label2.Text = "Developer name :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(49, 103);
            label3.Name = "label3";
            label3.Size = new Size(49, 15);
            label3.TabIndex = 2;
            label3.Text = "Project :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(49, 136);
            label4.Name = "label4";
            label4.Size = new Size(95, 15);
            label4.TabIndex = 3;
            label4.Text = "Contract status :";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(442, 70);
            label5.Name = "label5";
            label5.Size = new Size(85, 15);
            label5.TabIndex = 4;
            label5.Text = "Features done :";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(442, 103);
            label6.Name = "label6";
            label6.Size = new Size(76, 15);
            label6.TabIndex = 5;
            label6.Text = "Bugs found :";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(442, 136);
            label7.Name = "label7";
            label7.Size = new Size(72, 15);
            label7.TabIndex = 6;
            label7.Text = "Selected ID :";
            // 
            // lbl_selected
            // 
            lbl_selected.AutoSize = true;
            lbl_selected.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lbl_selected.Location = new Point(582, 136);
            lbl_selected.Name = "lbl_selected";
            lbl_selected.Size = new Size(0, 15);
            lbl_selected.TabIndex = 7;
            // 
            // lbl_result
            // 
            lbl_result.AutoSize = true;
            lbl_result.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lbl_result.ForeColor = Color.DarkGreen;
            lbl_result.Location = new Point(535, 190);
            lbl_result.Name = "lbl_result";
            lbl_result.Size = new Size(0, 15);
            lbl_result.TabIndex = 18;
            // 
            // tb_name
            // 
            tb_name.Location = new Point(203, 67);
            tb_name.Name = "tb_name";
            tb_name.Size = new Size(160, 23);
            tb_name.TabIndex = 8;
            // 
            // cb_project
            // 
            cb_project.DropDownStyle = ComboBoxStyle.DropDownList;
            cb_project.FormattingEnabled = true;
            cb_project.Location = new Point(203, 100);
            cb_project.Name = "cb_project";
            cb_project.Size = new Size(160, 23);
            cb_project.TabIndex = 9;
            // 
            // cb_kontrak
            // 
            cb_kontrak.DropDownStyle = ComboBoxStyle.DropDownList;
            cb_kontrak.FormattingEnabled = true;
            cb_kontrak.Items.AddRange(new object[] { "Permanent", "Contract", "Freelance", "Intern" });
            cb_kontrak.Location = new Point(203, 133);
            cb_kontrak.Name = "cb_kontrak";
            cb_kontrak.Size = new Size(160, 23);
            cb_kontrak.TabIndex = 10;
            // 
            // tb_feature
            // 
            tb_feature.Location = new Point(582, 67);
            tb_feature.Name = "tb_feature";
            tb_feature.Size = new Size(100, 23);
            tb_feature.TabIndex = 11;
            tb_feature.Text = "0";
            // 
            // tb_bugs
            // 
            tb_bugs.Location = new Point(582, 100);
            tb_bugs.Name = "tb_bugs";
            tb_bugs.Size = new Size(100, 23);
            tb_bugs.TabIndex = 12;
            tb_bugs.Text = "0";
            // 
            // bt_insert
            // 
            bt_insert.Location = new Point(52, 180);
            bt_insert.Name = "bt_insert";
            bt_insert.Size = new Size(110, 35);
            bt_insert.TabIndex = 13;
            bt_insert.Text = "Insert";
            bt_insert.UseVisualStyleBackColor = true;
            bt_insert.Click += bt_insert_Click;
            // 
            // bt_update
            // 
            bt_update.Location = new Point(172, 180);
            bt_update.Name = "bt_update";
            bt_update.Size = new Size(110, 35);
            bt_update.TabIndex = 14;
            bt_update.Text = "Update";
            bt_update.UseVisualStyleBackColor = true;
            bt_update.Click += bt_update_Click;
            // 
            // bt_delete
            // 
            bt_delete.Location = new Point(292, 180);
            bt_delete.Name = "bt_delete";
            bt_delete.Size = new Size(110, 35);
            bt_delete.TabIndex = 15;
            bt_delete.Text = "Delete";
            bt_delete.UseVisualStyleBackColor = true;
            bt_delete.Click += bt_delete_Click;
            // 
            // bt_clear
            // 
            bt_clear.Location = new Point(412, 180);
            bt_clear.Name = "bt_clear";
            bt_clear.Size = new Size(110, 35);
            bt_clear.TabIndex = 16;
            bt_clear.Text = "Clear";
            bt_clear.UseVisualStyleBackColor = true;
            bt_clear.Click += bt_clear_Click;
            // 
            // dg_display
            // 
            dg_display.AllowUserToAddRows = false;
            dg_display.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dg_display.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dg_display.Location = new Point(12, 230);
            dg_display.MultiSelect = false;
            dg_display.Name = "dg_display";
            dg_display.ReadOnly = true;
            dg_display.RowHeadersVisible = false;
            dg_display.RowTemplate.Height = 25;
            dg_display.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dg_display.Size = new Size(776, 208);
            dg_display.TabIndex = 17;
            dg_display.CellClick += dg_display_CellClick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dg_display);
            Controls.Add(bt_clear);
            Controls.Add(bt_delete);
            Controls.Add(bt_update);
            Controls.Add(bt_insert);
            Controls.Add(cb_kontrak);
            Controls.Add(cb_project);
            Controls.Add(tb_bugs);
            Controls.Add(tb_feature);
            Controls.Add(tb_name);
            Controls.Add(lbl_result);
            Controls.Add(lbl_selected);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Developer Team Performance Tracker";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dg_display).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label lbl_selected;
        private Label lbl_result;
        private TextBox tb_name;
        private TextBox tb_feature;
        private TextBox tb_bugs;
        private ComboBox cb_project;
        private ComboBox cb_kontrak;
        private Button bt_insert;
        private Button bt_update;
        private Button bt_delete;
        private Button bt_clear;
        private DataGridView dg_display;
    }
}
