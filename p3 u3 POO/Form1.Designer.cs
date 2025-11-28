namespace p3_u3_POO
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
            this.txtProducto = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtCantidad = new System.Windows.Forms.TextBox();
            this.txtPrecio = new System.Windows.Forms.TextBox();
            this.rbtnRegular = new System.Windows.Forms.RadioButton();
            this.rbtnExpress = new System.Windows.Forms.RadioButton();
            this.btnSelectEnvio = new System.Windows.Forms.Button();
            this.lblOrden = new System.Windows.Forms.Label();
            this.btnEnviarOrden = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(204, 57);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(50, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Producto";
            // 
            // txtProducto
            // 
            this.txtProducto.Location = new System.Drawing.Point(274, 49);
            this.txtProducto.Name = "txtProducto";
            this.txtProducto.Size = new System.Drawing.Size(100, 20);
            this.txtProducto.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(204, 92);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(49, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Cantidad";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(203, 128);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(37, 13);
            this.label3.TabIndex = 3;
            this.label3.Text = "Precio";
            // 
            // txtCantidad
            // 
            this.txtCantidad.Location = new System.Drawing.Point(274, 89);
            this.txtCantidad.Name = "txtCantidad";
            this.txtCantidad.Size = new System.Drawing.Size(100, 20);
            this.txtCantidad.TabIndex = 4;
            // 
            // txtPrecio
            // 
            this.txtPrecio.Location = new System.Drawing.Point(274, 128);
            this.txtPrecio.Name = "txtPrecio";
            this.txtPrecio.Size = new System.Drawing.Size(100, 20);
            this.txtPrecio.TabIndex = 5;
            // 
            // rbtnRegular
            // 
            this.rbtnRegular.AutoSize = true;
            this.rbtnRegular.Location = new System.Drawing.Point(486, 57);
            this.rbtnRegular.Name = "rbtnRegular";
            this.rbtnRegular.Size = new System.Drawing.Size(92, 17);
            this.rbtnRegular.TabIndex = 6;
            this.rbtnRegular.TabStop = true;
            this.rbtnRegular.Text = "Envio Regular";
            this.rbtnRegular.UseVisualStyleBackColor = true;
            // 
            // rbtnExpress
            // 
            this.rbtnExpress.AutoSize = true;
            this.rbtnExpress.Location = new System.Drawing.Point(486, 88);
            this.rbtnExpress.Name = "rbtnExpress";
            this.rbtnExpress.Size = new System.Drawing.Size(92, 17);
            this.rbtnExpress.TabIndex = 7;
            this.rbtnExpress.TabStop = true;
            this.rbtnExpress.Text = "Envio Express";
            this.rbtnExpress.UseVisualStyleBackColor = true;
            // 
            // btnSelectEnvio
            // 
            this.btnSelectEnvio.Location = new System.Drawing.Point(658, 66);
            this.btnSelectEnvio.Name = "btnSelectEnvio";
            this.btnSelectEnvio.Size = new System.Drawing.Size(75, 23);
            this.btnSelectEnvio.TabIndex = 8;
            this.btnSelectEnvio.Text = "Seleccionar";
            this.btnSelectEnvio.UseVisualStyleBackColor = true;
            this.btnSelectEnvio.Click += new System.EventHandler(this.btnSelectEnvio_Click);
            // 
            // lblOrden
            // 
            this.lblOrden.AutoSize = true;
            this.lblOrden.Location = new System.Drawing.Point(239, 245);
            this.lblOrden.Name = "lblOrden";
            this.lblOrden.Size = new System.Drawing.Size(36, 13);
            this.lblOrden.TabIndex = 9;
            this.lblOrden.Text = "Orden";
            // 
            // btnEnviarOrden
            // 
            this.btnEnviarOrden.Location = new System.Drawing.Point(299, 261);
            this.btnEnviarOrden.Name = "btnEnviarOrden";
            this.btnEnviarOrden.Size = new System.Drawing.Size(75, 41);
            this.btnEnviarOrden.TabIndex = 10;
            this.btnEnviarOrden.Text = "Enviar Orden";
            this.btnEnviarOrden.UseVisualStyleBackColor = true;
            this.btnEnviarOrden.Click += new System.EventHandler(this.btnEnviarOrden_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.Location = new System.Drawing.Point(219, 261);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(75, 41);
            this.btnCancelar.TabIndex = 11;
            this.btnCancelar.Text = "CANCELAR";
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnEnviarOrden);
            this.Controls.Add(this.lblOrden);
            this.Controls.Add(this.btnSelectEnvio);
            this.Controls.Add(this.rbtnExpress);
            this.Controls.Add(this.rbtnRegular);
            this.Controls.Add(this.txtPrecio);
            this.Controls.Add(this.txtCantidad);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtProducto);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtProducto;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtCantidad;
        private System.Windows.Forms.TextBox txtPrecio;
        private System.Windows.Forms.RadioButton rbtnRegular;
        private System.Windows.Forms.RadioButton rbtnExpress;
        private System.Windows.Forms.Button btnSelectEnvio;
        private System.Windows.Forms.Label lblOrden;
        private System.Windows.Forms.Button btnEnviarOrden;
        private System.Windows.Forms.Button btnCancelar;
    }
}

