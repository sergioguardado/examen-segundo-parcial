namespace project__examen
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lbltour = new System.Windows.Forms.Label();
            this.pctbimagen = new System.Windows.Forms.PictureBox();
            this.dtmpFechavisita = new System.Windows.Forms.DateTimePicker();
            this.cmbtour = new System.Windows.Forms.ComboBox();
            this.lstbxtour = new System.Windows.Forms.ListBox();
            this.lstbxVisitas = new System.Windows.Forms.ListBox();
            this.btnregistrar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pctbimagen)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(70, 28);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(195, 29);
            this.label1.TabIndex = 0;
            this.label1.Text = "Registro de Visitas Turisticas";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(45, 86);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(71, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Tipo de Tour:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(45, 127);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(83, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Fecha de Visita:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(45, 333);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(40, 13);
            this.label4.TabIndex = 3;
            this.label4.Text = "Visitas:";
            // 
            // lbltour
            // 
            this.lbltour.AutoSize = true;
            this.lbltour.Location = new System.Drawing.Point(361, 250);
            this.lbltour.Name = "lbltour";
            this.lbltour.Size = new System.Drawing.Size(10, 13);
            this.lbltour.TabIndex = 4;
            this.lbltour.Text = ".";
            this.lbltour.Click += new System.EventHandler(this.lbltour_Click);
            // 
            // pctbimagen
            // 
            this.pctbimagen.Image = global::project__examen.Properties.Resources.tour_guiado;
            this.pctbimagen.Location = new System.Drawing.Point(306, 143);
            this.pctbimagen.Name = "pctbimagen";
            this.pctbimagen.Size = new System.Drawing.Size(120, 104);
            this.pctbimagen.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pctbimagen.TabIndex = 5;
            this.pctbimagen.TabStop = false;
            // 
            // dtmpFechavisita
            // 
            this.dtmpFechavisita.Location = new System.Drawing.Point(48, 143);
            this.dtmpFechavisita.Name = "dtmpFechavisita";
            this.dtmpFechavisita.Size = new System.Drawing.Size(202, 20);
            this.dtmpFechavisita.TabIndex = 6;
            this.dtmpFechavisita.ValueChanged += new System.EventHandler(this.dtmpFechavisita_ValueChanged);
            // 
            // cmbtour
            // 
            this.cmbtour.FormattingEnabled = true;
            this.cmbtour.Location = new System.Drawing.Point(144, 83);
            this.cmbtour.Name = "cmbtour";
            this.cmbtour.Size = new System.Drawing.Size(121, 21);
            this.cmbtour.TabIndex = 7;
            this.cmbtour.SelectedIndexChanged += new System.EventHandler(this.cmbtour_SelectedIndexChanged);
            // 
            // lstbxtour
            // 
            this.lstbxtour.FormattingEnabled = true;
            this.lstbxtour.Location = new System.Drawing.Point(306, 310);
            this.lstbxtour.Name = "lstbxtour";
            this.lstbxtour.Size = new System.Drawing.Size(172, 95);
            this.lstbxtour.TabIndex = 8;
            this.lstbxtour.SelectedIndexChanged += new System.EventHandler(this.lstbxtour_SelectedIndexChanged);
            // 
            // lstbxVisitas
            // 
            this.lstbxVisitas.FormattingEnabled = true;
            this.lstbxVisitas.Location = new System.Drawing.Point(48, 349);
            this.lstbxVisitas.Name = "lstbxVisitas";
            this.lstbxVisitas.Size = new System.Drawing.Size(202, 56);
            this.lstbxVisitas.TabIndex = 9;
            this.lstbxVisitas.SelectedIndexChanged += new System.EventHandler(this.lstbxVisitas_SelectedIndexChanged);
            // 
            // btnregistrar
            // 
            this.btnregistrar.Location = new System.Drawing.Point(48, 442);
            this.btnregistrar.Name = "btnregistrar";
            this.btnregistrar.Size = new System.Drawing.Size(378, 37);
            this.btnregistrar.TabIndex = 10;
            this.btnregistrar.Text = "Registrar Visitas";
            this.btnregistrar.UseVisualStyleBackColor = true;
            this.btnregistrar.Click += new System.EventHandler(this.btnregistrar_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 503);
            this.Controls.Add(this.btnregistrar);
            this.Controls.Add(this.lstbxVisitas);
            this.Controls.Add(this.lstbxtour);
            this.Controls.Add(this.cmbtour);
            this.Controls.Add(this.dtmpFechavisita);
            this.Controls.Add(this.pctbimagen);
            this.Controls.Add(this.lbltour);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load_1);
            ((System.ComponentModel.ISupportInitialize)(this.pctbimagen)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lbltour;
        private System.Windows.Forms.PictureBox pctbimagen;
        private System.Windows.Forms.DateTimePicker dtmpFechavisita;
        private System.Windows.Forms.ComboBox cmbtour;
        private System.Windows.Forms.ListBox lstbxtour;
        private System.Windows.Forms.ListBox lstbxVisitas;
        private System.Windows.Forms.Button btnregistrar;
    }
}

