namespace GrupoE.F01_Rendicion_HDR
{
    partial class RendicionHDRMediaDistanciaForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBox2 = new GroupBox();
            label1 = new Label();
            IdHdrText = new TextBox();
            actualizarHDRbtn = new Button();
            groupBox3 = new GroupBox();
            label2 = new Label();
            ResumenHDList = new ListView();
            IDHDRCol = new ColumnHeader();
            AceptarBtn = new Button();
            CancelarBtn = new Button();
            CumplidaBtn = new RadioButton();
            NoCumplidaBtn = new RadioButton();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(NoCumplidaBtn);
            groupBox2.Controls.Add(CumplidaBtn);
            groupBox2.Controls.Add(label1);
            groupBox2.Controls.Add(IdHdrText);
            groupBox2.Controls.Add(actualizarHDRbtn);
            groupBox2.Location = new Point(15, 12);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(431, 189);
            groupBox2.TabIndex = 7;
            groupBox2.TabStop = false;
            groupBox2.Text = "Rendicion de hoja de ruta";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(19, 26);
            label1.Name = "label1";
            label1.Size = new Size(86, 15);
            label1.TabIndex = 10;
            label1.Text = "ID Hoja de ruta";
            // 
            // IdHdrText
            // 
            IdHdrText.Location = new Point(19, 44);
            IdHdrText.Name = "IdHdrText";
            IdHdrText.Size = new Size(389, 23);
            IdHdrText.TabIndex = 9;
            // 
            // actualizarHDRbtn
            // 
            actualizarHDRbtn.Location = new Point(19, 143);
            actualizarHDRbtn.Name = "actualizarHDRbtn";
            actualizarHDRbtn.Size = new Size(389, 23);
            actualizarHDRbtn.TabIndex = 8;
            actualizarHDRbtn.Text = "Actualizar hoja de ruta";
            actualizarHDRbtn.UseVisualStyleBackColor = true;
            actualizarHDRbtn.Click += actualizarHDRbtn_Click;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(label2);
            groupBox3.Controls.Add(ResumenHDList);
            groupBox3.Location = new Point(15, 222);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(431, 178);
            groupBox3.TabIndex = 9;
            groupBox3.TabStop = false;
            groupBox3.Text = "Resumen";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(15, 22);
            label2.Name = "label2";
            label2.Size = new Size(204, 15);
            label2.TabIndex = 4;
            label2.Text = "Resumen de hojas de ruta cumplidas:";
            // 
            // ResumenHDList
            // 
            ResumenHDList.Columns.AddRange(new ColumnHeader[] { IDHDRCol });
            ResumenHDList.Location = new Point(15, 49);
            ResumenHDList.Name = "ResumenHDList";
            ResumenHDList.Size = new Size(397, 101);
            ResumenHDList.TabIndex = 0;
            ResumenHDList.UseCompatibleStateImageBehavior = false;
            ResumenHDList.View = View.Details;
            // 
            // IDHDRCol
            // 
            IDHDRCol.Text = "ID HDR";
            // 
            // AceptarBtn
            // 
            AceptarBtn.Location = new Point(258, 424);
            AceptarBtn.Name = "AceptarBtn";
            AceptarBtn.Size = new Size(84, 23);
            AceptarBtn.TabIndex = 10;
            AceptarBtn.Text = "Aceptar";
            AceptarBtn.UseVisualStyleBackColor = true;
            AceptarBtn.Click += AceptarBtn_Click;
            // 
            // CancelarBtn
            // 
            CancelarBtn.Location = new Point(362, 424);
            CancelarBtn.Name = "CancelarBtn";
            CancelarBtn.Size = new Size(84, 23);
            CancelarBtn.TabIndex = 11;
            CancelarBtn.Text = "Cancelar";
            CancelarBtn.UseVisualStyleBackColor = true;
            CancelarBtn.Click += CancelarBtn_Click;
            // 
            // CumplidaBtn
            // 
            CumplidaBtn.AutoSize = true;
            CumplidaBtn.Location = new Point(19, 94);
            CumplidaBtn.Name = "CumplidaBtn";
            CumplidaBtn.Size = new Size(77, 19);
            CumplidaBtn.TabIndex = 11;
            CumplidaBtn.TabStop = true;
            CumplidaBtn.Text = "Cumplida";
            CumplidaBtn.UseVisualStyleBackColor = true;
            // 
            // NoCumplidaBtn
            // 
            NoCumplidaBtn.AutoSize = true;
            NoCumplidaBtn.Location = new Point(314, 94);
            NoCumplidaBtn.Name = "NoCumplidaBtn";
            NoCumplidaBtn.Size = new Size(94, 19);
            NoCumplidaBtn.TabIndex = 12;
            NoCumplidaBtn.TabStop = true;
            NoCumplidaBtn.Text = "No cumplida";
            NoCumplidaBtn.UseVisualStyleBackColor = true;
            // 
            // RendicionHDRMediaDistanciaForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(460, 467);
            Controls.Add(CancelarBtn);
            Controls.Add(AceptarBtn);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Name = "RendicionHDRMediaDistanciaForm";
            Text = "RendicionHojasDeRuta";
            Load += RendicionHDRMediaDistanciaForm_Load;
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private GroupBox groupBox2;
        private Button actualizarHDRbtn;
        private GroupBox groupBox3;
        private Label label2;
        private ListView ResumenHDList;
        private Button AceptarBtn;
        private Button CancelarBtn;
        private ColumnHeader IDHDRCol;
        private Label label1;
        private TextBox IdHdrText;
        private RadioButton NoCumplidaBtn;
        private RadioButton CumplidaBtn;
    }
}
