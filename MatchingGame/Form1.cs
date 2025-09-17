using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MatchingGame
{
    public partial class Form1 : Form
    {
        private readonly Random randomNumberGenerator = new Random();
        private readonly List<string> iconPool = new List<string>()
        {
            "!", "!", "N", "N", ",", ",", "b", "b",
            "v", "v", "w", "w", "z", "z", "c", "c"
        };

        private Label firstClickedLabel;
        private Label secondClickedLabel;

        public Form1()
        {
            InitializeComponent();
            AssignIconsToSquares();
        }

        private void AssignIconsToSquares()
        {
            // Create a working copy so we can remove as we assign
            List<string> availableIcons = new List<string>(iconPool);

            foreach (Control control in tableLayoutPanel1.Controls)
            {
                Label iconLabel = control as Label;
                if (iconLabel == null)
                {
                    continue;
                }

                int randomIndex = randomNumberGenerator.Next(availableIcons.Count);
                string selectedIcon = availableIcons[randomIndex];
                availableIcons.RemoveAt(randomIndex);

                iconLabel.Text = selectedIcon;
                iconLabel.ForeColor = iconLabel.BackColor; // hide
            }
        }

        private void label_Click(object sender, EventArgs e)
        {
            if (timer1.Enabled)
            {
                return;
            }

            Label clickedLabel = sender as Label;
            if (clickedLabel == null)
            {
                return;
            }

            if (clickedLabel.ForeColor == Color.Black)
            {
                return; // already revealed
            }

            if (firstClickedLabel == null)
            {
                firstClickedLabel = clickedLabel;
                firstClickedLabel.ForeColor = Color.Black;
                return;
            }

            secondClickedLabel = clickedLabel;
            secondClickedLabel.ForeColor = Color.Black;

            CheckForWinner();

            if (firstClickedLabel.Text == secondClickedLabel.Text)
            {
                firstClickedLabel = null;
                secondClickedLabel = null;
                return;
            }

            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Stop();

            if (firstClickedLabel != null)
            {
                firstClickedLabel.ForeColor = firstClickedLabel.BackColor;
            }

            if (secondClickedLabel != null)
            {
                secondClickedLabel.ForeColor = secondClickedLabel.BackColor;
            }

            firstClickedLabel = null;
            secondClickedLabel = null;
        }

        private void CheckForWinner()
        {
            foreach (Control control in tableLayoutPanel1.Controls)
            {
                Label iconLabel = control as Label;
                if (iconLabel == null)
                {
                    continue;
                }

                if (iconLabel.ForeColor == iconLabel.BackColor)
                {
                    return; // found a hidden icon, not done yet
                }
            }

            MessageBox.Show("You matched all the icons!", "Congratulations");
            ResetGame();
        }

        private void ResetGame()
        {
            firstClickedLabel = null;
            secondClickedLabel = null;

            // Put icons back into the pool and reshuffle
            AssignIconsToSquares();
        }
    }
}
