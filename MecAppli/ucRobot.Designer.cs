using System.Drawing;

namespace Space_Name_Mecapitronic
{
    partial class ucRobot
    {
        /// <summary> 
        /// Variable nécessaire au concepteur.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Nettoyage des ressources utilisées.
        /// </summary>
        /// <param name="disposing">true si les ressources managées doivent être supprimées ; sinon, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur de composants

        /// <summary> 
        /// Méthode requise pour la prise en charge du concepteur - ne modifiez pas 
        /// le contenu de cette méthode avec l'éditeur de code.
        /// </summary>
        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // ucRobot
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = Color.Transparent;
            this.Name = "ucRobot";
            this.LocationChanged += new System.EventHandler(this.ucRobot_LocationChanged);
            this.SizeChanged += new System.EventHandler(this.ucRobot_SizeChanged);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.ucRobot_Paint);
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ucRobot_MouseDown);
            this.MouseMove += new System.Windows.Forms.MouseEventHandler(this.ucRobot_MouseMove);
            this.MouseUp += new System.Windows.Forms.MouseEventHandler(this.ucRobot_MouseUp);
            this.ResumeLayout(false);

        }

        #endregion
    }
}
