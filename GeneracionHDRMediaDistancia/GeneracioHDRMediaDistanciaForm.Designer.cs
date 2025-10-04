namespace GrupoE.GeneracionHDRMediaDistancia
{
    partial class GeneracioHDRMediaDistanciaForm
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
            textBox1 = new TextBox();
            label1 = new Label();
            label2 = new Label();
            listView1 = new ListView();
            columnHeader1 = new ColumnHeader();
            button6 = new Button();
            button7 = new Button();
            button1 = new Button();
            groupBox1 = new GroupBox();
            button2 = new Button();
            groupBox2 = new GroupBox();
            listView3 = new ListView();
            columnHeader3 = new ColumnHeader();
            label4 = new Label();
            listView2 = new ListView();
            columnHeader2 = new ColumnHeader();
            label3 = new Label();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Location = new Point(23, 43);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(100, 23);
            textBox1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(23, 25);
            label1.Name = "label1";
            label1.Size = new Size(30, 15);
            label1.TabIndex = 1;
            label1.Text = "DNI ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(11, 29);
            label2.Name = "label2";
            label2.Size = new Size(130, 15);
            label2.TabIndex = 4;
            label2.Text = "Hoja de ruta asignadas:";
            // 
            // listView1
            // 
            listView1.Columns.AddRange(new ColumnHeader[] { columnHeader1 });
            listView1.Location = new Point(11, 56);
            listView1.Name = "listView1";
            listView1.Size = new Size(395, 101);
            listView1.TabIndex = 5;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.View = View.Details;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "ID HDR";
            // 
            // button6
            // 
            button6.Location = new Point(235, 608);
            button6.Name = "button6";
            button6.Size = new Size(84, 23);
            button6.TabIndex = 11;
            button6.Text = "Aceptar";
            button6.UseVisualStyleBackColor = true;
            // 
            // button7
            // 
            button7.Location = new Point(334, 608);
            button7.Name = "button7";
            button7.Size = new Size(84, 23);
            button7.TabIndex = 12;
            button7.Text = "Cancelar";
            button7.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.Location = new Point(129, 43);
            button1.Name = "button1";
            button1.Size = new Size(137, 23);
            button1.TabIndex = 2;
            button1.Text = "Buscar";
            button1.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(button2);
            groupBox1.Controls.Add(button1);
            groupBox1.Controls.Add(textBox1);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(418, 97);
            groupBox1.TabIndex = 13;
            groupBox1.TabStop = false;
            groupBox1.Text = "Busqueda por fletero";
            // 
            // button2
            // 
            button2.Location = new Point(269, 42);
            button2.Name = "button2";
            button2.Size = new Size(137, 23);
            button2.TabIndex = 3;
            button2.Text = "Limpiar filtro";
            button2.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(listView3);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(listView2);
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(listView1);
            groupBox2.Controls.Add(label2);
            groupBox2.Location = new Point(12, 129);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(418, 459);
            groupBox2.TabIndex = 14;
            groupBox2.TabStop = false;
            groupBox2.Text = "Generación";
            // 
            // listView3
            // 
            listView3.Columns.AddRange(new ColumnHeader[] { columnHeader3 });
            listView3.Location = new Point(11, 334);
            listView3.Name = "listView3";
            listView3.Size = new Size(395, 101);
            listView3.TabIndex = 9;
            listView3.UseCompatibleStateImageBehavior = false;
            listView3.View = View.Details;
            // 
            // columnHeader3
            // 
            columnHeader3.Text = "Trackings";
            columnHeader3.Width = 100;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(11, 316);
            label4.Name = "label4";
            label4.Size = new Size(151, 15);
            label4.TabIndex = 8;
            label4.Text = "Guias a imprimir para retiro";
            // 
            // listView2
            // 
            listView2.Columns.AddRange(new ColumnHeader[] { columnHeader2 });
            listView2.Location = new Point(11, 191);
            listView2.Name = "listView2";
            listView2.Size = new Size(395, 101);
            listView2.TabIndex = 7;
            listView2.UseCompatibleStateImageBehavior = false;
            listView2.View = View.Details;
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "Dirección: Domicilio o Agencia";
            columnHeader2.Width = 200;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(11, 173);
            label3.Name = "label3";
            label3.Size = new Size(146, 15);
            label3.TabIndex = 6;
            label3.Text = "Resumen de hojas de ruta:";
            // 
            // GeneracioHDRMediaDistanciaForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(442, 643);
            Controls.Add(button7);
            Controls.Add(button6);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "GeneracioHDRMediaDistanciaForm";
            Text = "GeneracionHDRMediaDistancia";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TextBox textBox1;
        private Label label1;
        private Label label2;
        private ListView listView1;
        private ColumnHeader columnHeader1;
        private Button button6;
        private Button button7;
        private Button button1;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private Button button2;
        private ListView listView2;
        private ColumnHeader columnHeader2;
        private Label label3;
        private ListView listView3;
        private ColumnHeader columnHeader3;
        private Label label4;
    }
}