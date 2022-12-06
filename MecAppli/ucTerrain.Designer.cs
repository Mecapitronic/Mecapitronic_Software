namespace Space_Name_Mecapitronic
{
    partial class ucTerrain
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ucTerrain));
            this.ucRobot1 = new Space_Name_Mecapitronic.ucRobot();
            this.SuspendLayout();
            // 
            // ucRobot1
            // 
            this.ucRobot1.Angle = 0F;
            this.ucRobot1.BackColor = System.Drawing.Color.Transparent;
            this.ucRobot1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("ucRobot1.BackgroundImage")));
            this.ucRobot1.ImageOpacity = 100F;
            this.ucRobot1.Location = new System.Drawing.Point(35, 45);
            this.ucRobot1.Name = "ucRobot1";
            this.ucRobot1.radar = null;
            this.ucRobot1.Size = new System.Drawing.Size(152, 150);
            this.ucRobot1.TabIndex = 0;
            this.ucRobot1.Tolerance = 0;
            // 
            // ucTerrain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackgroundImage = global::Space_Name_Mecapitronic.Properties.Resources.terrain_2023;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.Controls.Add(this.ucRobot1);
            this.Margin = new System.Windows.Forms.Padding(0);
            this.Name = "ucTerrain";
            this.Size = new System.Drawing.Size(400, 600);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.ucTerrain_Paint);
            this.ResumeLayout(false);

        }

        #endregion

        private ucRobot ucRobot1;
    }
}
