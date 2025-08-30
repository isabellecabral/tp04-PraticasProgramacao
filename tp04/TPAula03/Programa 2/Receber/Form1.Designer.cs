namespace Receber
{
    partial class Form1
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.lb_Chat = new System.Windows.Forms.ListBox();
            this.bt_Ativar = new System.Windows.Forms.Button();
            this.bt_Enviar = new System.Windows.Forms.Button();
            this.tb_Mensagem = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // lb_Chat
            // 
            this.lb_Chat.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_Chat.FormattingEnabled = true;
            this.lb_Chat.ItemHeight = 25;
            this.lb_Chat.Location = new System.Drawing.Point(43, 83);
            this.lb_Chat.Name = "lb_Chat";
            this.lb_Chat.Size = new System.Drawing.Size(513, 229);
            this.lb_Chat.TabIndex = 0;
            // 
            // bt_Ativar
            // 
            this.bt_Ativar.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bt_Ativar.Location = new System.Drawing.Point(43, 25);
            this.bt_Ativar.Name = "bt_Ativar";
            this.bt_Ativar.Size = new System.Drawing.Size(512, 41);
            this.bt_Ativar.TabIndex = 1;
            this.bt_Ativar.Text = "Ativar Recebimento";
            this.bt_Ativar.UseVisualStyleBackColor = true;
            this.bt_Ativar.Click += new System.EventHandler(this.button1_Click);
            // 
            // bt_Enviar
            // 
            this.bt_Enviar.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bt_Enviar.Location = new System.Drawing.Point(430, 356);
            this.bt_Enviar.Name = "bt_Enviar";
            this.bt_Enviar.Size = new System.Drawing.Size(126, 31);
            this.bt_Enviar.TabIndex = 4;
            this.bt_Enviar.Text = "Enviar";
            this.bt_Enviar.UseVisualStyleBackColor = true;
            this.bt_Enviar.Click += new System.EventHandler(this.bt_Enviar_Click);
            // 
            // tb_Mensagem
            // 
            this.tb_Mensagem.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Mensagem.Location = new System.Drawing.Point(43, 356);
            this.tb_Mensagem.Name = "tb_Mensagem";
            this.tb_Mensagem.Size = new System.Drawing.Size(362, 31);
            this.tb_Mensagem.TabIndex = 3;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(650, 432);
            this.Controls.Add(this.bt_Enviar);
            this.Controls.Add(this.tb_Mensagem);
            this.Controls.Add(this.bt_Ativar);
            this.Controls.Add(this.lb_Chat);
            this.Name = "Form1";
            this.Text = "Form1";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox lb_Chat;
        private System.Windows.Forms.Button bt_Ativar;
        private System.Windows.Forms.Button bt_Enviar;
        private System.Windows.Forms.TextBox tb_Mensagem;
    }
}

