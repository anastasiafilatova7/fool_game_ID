namespace fool_game_ID
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.labelCompCards = new System.Windows.Forms.Label();
            this.labelWhoFliporChop = new System.Windows.Forms.Label();
            this.flowLayoutPanelTable = new System.Windows.Forms.FlowLayoutPanel();
            this.flowLayoutPanelUserCards = new System.Windows.Forms.FlowLayoutPanel();
            this.buttonTake = new System.Windows.Forms.Button();
            this.buttonBeaten = new System.Windows.Forms.Button();
            this.buttonNewGame = new System.Windows.Forms.Button();
            this.labelCardsDeck = new System.Windows.Forms.Label();
            this.labelTrumpCard = new System.Windows.Forms.Label();
            this.labelIsGameEnd = new System.Windows.Forms.Label();
            this.labelExampleCompCards = new System.Windows.Forms.Label();
            this.labelExampleCountCard = new System.Windows.Forms.Label();
            this.labelExampleMainTrump = new System.Windows.Forms.Label();
            this.labelExampleStatusOfGame = new System.Windows.Forms.Label();
            this.labelExampleIsItPlayer = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // labelCompCards
            // 
            this.labelCompCards.AutoSize = true;
            this.labelCompCards.Location = new System.Drawing.Point(12, 9);
            this.labelCompCards.Name = "labelCompCards";
            this.labelCompCards.Size = new System.Drawing.Size(174, 20);
            this.labelCompCards.TabIndex = 0;
            this.labelCompCards.Text = "Карты у компьютера: ";
            // 
            // labelWhoFliporChop
            // 
            this.labelWhoFliporChop.AutoSize = true;
            this.labelWhoFliporChop.Location = new System.Drawing.Point(12, 111);
            this.labelWhoFliporChop.Name = "labelWhoFliporChop";
            this.labelWhoFliporChop.Size = new System.Drawing.Size(108, 20);
            this.labelWhoFliporChop.TabIndex = 1;
            this.labelWhoFliporChop.Text = "Ходит игрок:";
            // 
            // flowLayoutPanelTable
            // 
            this.flowLayoutPanelTable.Location = new System.Drawing.Point(32, 186);
            this.flowLayoutPanelTable.Name = "flowLayoutPanelTable";
            this.flowLayoutPanelTable.Size = new System.Drawing.Size(1252, 319);
            this.flowLayoutPanelTable.TabIndex = 2;
            // 
            // flowLayoutPanelUserCards
            // 
            this.flowLayoutPanelUserCards.Location = new System.Drawing.Point(241, 534);
            this.flowLayoutPanelUserCards.Name = "flowLayoutPanelUserCards";
            this.flowLayoutPanelUserCards.Size = new System.Drawing.Size(861, 299);
            this.flowLayoutPanelUserCards.TabIndex = 3;
            // 
            // buttonTake
            // 
            this.buttonTake.Location = new System.Drawing.Point(1191, 128);
            this.buttonTake.Name = "buttonTake";
            this.buttonTake.Size = new System.Drawing.Size(93, 55);
            this.buttonTake.TabIndex = 4;
            this.buttonTake.Text = "Взять";
            this.buttonTake.UseVisualStyleBackColor = true;
            this.buttonTake.Click += new System.EventHandler(this.buttonTake_Click);
            // 
            // buttonBeaten
            // 
            this.buttonBeaten.Location = new System.Drawing.Point(1092, 128);
            this.buttonBeaten.Name = "buttonBeaten";
            this.buttonBeaten.Size = new System.Drawing.Size(93, 55);
            this.buttonBeaten.TabIndex = 5;
            this.buttonBeaten.Text = "Бито";
            this.buttonBeaten.UseVisualStyleBackColor = true;
            this.buttonBeaten.Click += new System.EventHandler(this.buttonBeaten_Click);
            // 
            // buttonNewGame
            // 
            this.buttonNewGame.Location = new System.Drawing.Point(1092, 9);
            this.buttonNewGame.Name = "buttonNewGame";
            this.buttonNewGame.Size = new System.Drawing.Size(192, 53);
            this.buttonNewGame.TabIndex = 6;
            this.buttonNewGame.Text = "Новая игра";
            this.buttonNewGame.UseVisualStyleBackColor = true;
            // 
            // labelCardsDeck
            // 
            this.labelCardsDeck.AutoSize = true;
            this.labelCardsDeck.Location = new System.Drawing.Point(12, 45);
            this.labelCardsDeck.Name = "labelCardsDeck";
            this.labelCardsDeck.Size = new System.Drawing.Size(216, 20);
            this.labelCardsDeck.TabIndex = 7;
            this.labelCardsDeck.Text = "Количество карт в колоде:";
            // 
            // labelTrumpCard
            // 
            this.labelTrumpCard.AutoSize = true;
            this.labelTrumpCard.Location = new System.Drawing.Point(12, 77);
            this.labelTrumpCard.Name = "labelTrumpCard";
            this.labelTrumpCard.Size = new System.Drawing.Size(73, 20);
            this.labelTrumpCard.TabIndex = 8;
            this.labelTrumpCard.Text = "Козырь: ";
            // 
            // labelIsGameEnd
            // 
            this.labelIsGameEnd.AutoSize = true;
            this.labelIsGameEnd.Location = new System.Drawing.Point(12, 143);
            this.labelIsGameEnd.Name = "labelIsGameEnd";
            this.labelIsGameEnd.Size = new System.Drawing.Size(106, 20);
            this.labelIsGameEnd.TabIndex = 9;
            this.labelIsGameEnd.Text = "Статус игры:";
            // 
            // labelExampleCompCards
            // 
            this.labelExampleCompCards.AutoSize = true;
            this.labelExampleCompCards.BackColor = System.Drawing.Color.Black;
            this.labelExampleCompCards.ForeColor = System.Drawing.Color.Red;
            this.labelExampleCompCards.Location = new System.Drawing.Point(192, 9);
            this.labelExampleCompCards.Name = "labelExampleCompCards";
            this.labelExampleCompCards.Size = new System.Drawing.Size(51, 20);
            this.labelExampleCompCards.TabIndex = 11;
            this.labelExampleCompCards.Text = "label1";
            // 
            // labelExampleCountCard
            // 
            this.labelExampleCountCard.AutoSize = true;
            this.labelExampleCountCard.BackColor = System.Drawing.Color.Black;
            this.labelExampleCountCard.ForeColor = System.Drawing.Color.Red;
            this.labelExampleCountCard.Location = new System.Drawing.Point(237, 45);
            this.labelExampleCountCard.Name = "labelExampleCountCard";
            this.labelExampleCountCard.Size = new System.Drawing.Size(51, 20);
            this.labelExampleCountCard.TabIndex = 12;
            this.labelExampleCountCard.Text = "label2";
            // 
            // labelExampleMainTrump
            // 
            this.labelExampleMainTrump.AutoSize = true;
            this.labelExampleMainTrump.BackColor = System.Drawing.Color.Black;
            this.labelExampleMainTrump.ForeColor = System.Drawing.Color.Red;
            this.labelExampleMainTrump.Location = new System.Drawing.Point(91, 77);
            this.labelExampleMainTrump.Name = "labelExampleMainTrump";
            this.labelExampleMainTrump.Size = new System.Drawing.Size(51, 20);
            this.labelExampleMainTrump.TabIndex = 15;
            this.labelExampleMainTrump.Text = "label2";
            // 
            // labelExampleStatusOfGame
            // 
            this.labelExampleStatusOfGame.AutoSize = true;
            this.labelExampleStatusOfGame.BackColor = System.Drawing.Color.Black;
            this.labelExampleStatusOfGame.ForeColor = System.Drawing.Color.Red;
            this.labelExampleStatusOfGame.Location = new System.Drawing.Point(124, 143);
            this.labelExampleStatusOfGame.Name = "labelExampleStatusOfGame";
            this.labelExampleStatusOfGame.Size = new System.Drawing.Size(51, 20);
            this.labelExampleStatusOfGame.TabIndex = 13;
            this.labelExampleStatusOfGame.Text = "label2";
            // 
            // labelExampleIsItPlayer
            // 
            this.labelExampleIsItPlayer.AutoSize = true;
            this.labelExampleIsItPlayer.BackColor = System.Drawing.Color.Black;
            this.labelExampleIsItPlayer.ForeColor = System.Drawing.Color.Red;
            this.labelExampleIsItPlayer.Location = new System.Drawing.Point(124, 111);
            this.labelExampleIsItPlayer.Name = "labelExampleIsItPlayer";
            this.labelExampleIsItPlayer.Size = new System.Drawing.Size(51, 20);
            this.labelExampleIsItPlayer.TabIndex = 14;
            this.labelExampleIsItPlayer.Text = "label2";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1314, 884);
            this.Controls.Add(this.labelExampleMainTrump);
            this.Controls.Add(this.labelExampleIsItPlayer);
            this.Controls.Add(this.labelExampleStatusOfGame);
            this.Controls.Add(this.labelExampleCountCard);
            this.Controls.Add(this.labelExampleCompCards);
            this.Controls.Add(this.labelIsGameEnd);
            this.Controls.Add(this.labelTrumpCard);
            this.Controls.Add(this.labelCardsDeck);
            this.Controls.Add(this.buttonNewGame);
            this.Controls.Add(this.buttonBeaten);
            this.Controls.Add(this.buttonTake);
            this.Controls.Add(this.flowLayoutPanelUserCards);
            this.Controls.Add(this.flowLayoutPanelTable);
            this.Controls.Add(this.labelWhoFliporChop);
            this.Controls.Add(this.labelCompCards);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelCompCards;
        private System.Windows.Forms.Label labelWhoFliporChop;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelTable;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelUserCards;
        private System.Windows.Forms.Button buttonTake;
        private System.Windows.Forms.Button buttonBeaten;
        private System.Windows.Forms.Button buttonNewGame;
        private System.Windows.Forms.Label labelCardsDeck;
        private System.Windows.Forms.Label labelTrumpCard;
        private System.Windows.Forms.Label labelIsGameEnd;
        private System.Windows.Forms.Label labelExampleCompCards;
        private System.Windows.Forms.Label labelExampleCountCard;
        private System.Windows.Forms.Label labelExampleMainTrump;
        private System.Windows.Forms.Label labelExampleStatusOfGame;
        private System.Windows.Forms.Label labelExampleIsItPlayer;
    }
}

