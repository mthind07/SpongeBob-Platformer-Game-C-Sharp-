using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
//Manraj Thind
//SpongeBob Platform Game

namespace SpongeBobPlatformer
{
    public partial class Form1 : Form
    {
        //create a series of bool variables for right, left, jump and gameover
        bool goLeft, goRight, jumping, GameOver;

        //int variables for the speed, force and score for player, platform and enemy
        int jumpSpeed;
        int force;
        int score = 0;
        int playerSpeed = 7;
        int vertSpeed = 3;
        int enemySpeed1 = 3;
        int enemySpeed2 = 3;
        int enemySpeed3 = 3;

        //create bool to face right for bullet and bulletspeed
        bool facingRight = true;
        int bulletSpeed = 20;


        public Form1()
        {
            InitializeComponent();

            //Spongebob picture
            player1.Image = Properties.Resources.spongegun;
            player1.SizeMode = PictureBoxSizeMode.StretchImage;

            //SpongeBot picture
            enemy1.Image = Properties.Resources.spongebot;
            enemy1.SizeMode = PictureBoxSizeMode.StretchImage;

            enemy2.Image = Properties.Resources.spongebot;
            enemy2.SizeMode = PictureBoxSizeMode.StretchImage;

            enemy3.Image = Properties.Resources.spongebot;
            enemy3.SizeMode = PictureBoxSizeMode.StretchImage;

            //Secret Formula picture
            secretFormula.Image = Properties.Resources.formula;
            secretFormula.SizeMode = PictureBoxSizeMode.StretchImage;

            //Krabby Patties picture
            foreach (Control x in this.Controls)
            {
                if (x is PictureBox && x.Tag != null && x.Tag.ToString() == "Patties")
                {
                    PictureBox krabby = (PictureBox)x;

                    krabby.Image = Properties.Resources.krabbypatty;
                    krabby.SizeMode = PictureBoxSizeMode.StretchImage;
                }
            }

            //add key preview as otherwise keys disabled when control message clicked
            this.KeyPreview = true;
        }

        //create a timer to start the game and set interval to 20
        private void GameTimeStart(object sender, EventArgs e)
        {
            //create the txt for the score and what it should be outputing
            txtScore.Text = "Krabby Patties: " + score;

            //make sure the player is able to jump by adding jump speed to top of player
            player1.Top += jumpSpeed;

            //make if statements for the left and right that adds playerspeed to both
            if(goLeft == true) 
            {
                player1.Left -= playerSpeed;
            }
            if (goRight == true)
            {
                player1.Left += playerSpeed;
            }

            //have it set to how much the player is able to jump and when that option is allowed
            if (jumping == true && force < 0)
            {
                jumping = false;
            }

            if (jumping == true)
            {
                jumpSpeed = -8;
                force -= 1;
            }
            else
            {
                jumpSpeed = 10;
            }

            //make a foreach to check whenever the player interacts with the platform, patties and enemies
            foreach(Control x in this.Controls)
            {
                if (x is PictureBox)
                {
                    //if player interacts with platform it gets to the position where it should land
                    //and not phase through it
                    //each platform has tag "platform"
                    if ((string)x.Tag == "platform")
                    {
                        if (player1.Bounds.IntersectsWith(x.Bounds))
                        {
                            force = 8;
                            player1.Top = x.Top - player1.Height;


                        }

                        x.BringToFront();

                    }

                    //if tag = patties and player touches it, it adds to score and goes invisible to signal player has it
                    if((string)x.Tag == "Patties")
                    {
                        if (player1.Bounds.IntersectsWith(x.Bounds) && x.Visible == true)
                        {
                            x.Visible = false;
                            score++;
                        }
                    }

                    //if tag = evil(enemies), game stops, gameover is set to true and the scoreboard is updated 
                    if ((string)x.Tag == "evil")
                    {
                        if (player1.Bounds.IntersectsWith(x.Bounds))
                        {
                            gameTimer.Stop();
                            GameOver = true;
                            txtScore.Text = "Krabby Patties: " + score + Environment.NewLine + "GAME OVER!";

                        }
                    }

                }
            }

            //create a foreach loop that makes the bullet move by checking the right and left sides
            foreach (Control bullet in this.Controls)
            {
                if(bullet is PictureBox && bullet.Tag != null)
                {
                    //if fired from the right it moves there
                    if(bullet.Tag.ToString() == "bulletRight")
                    {
                        bullet.Left += bulletSpeed;
                    }
                    //if from the left it moves there at assigned bullet speed
                    if(bullet.Tag.ToString() == "bulletLeft")
                    {
                        bullet.Left -= bulletSpeed;

                    }
                }
            }

            //create a foreach loop that destroys the enemies 
            foreach (Control bullet in this.Controls)
            {
                foreach (Control evil in this.Controls)
                {
                    //check the tags to make sure those are the ones being used 
                    if (bullet.Tag != null & evil.Tag != null)
                    {
                        //bool to see if the bullet is fired either left or right and one to see if its the enemy
                        bool isBullet = bullet.Tag.ToString() == "bulletRight" || bullet.Tag.ToString() == "bulletLeft";
                        bool isEnemy = evil.Tag.ToString() == "evil";

                        if(isBullet && isEnemy)
                        {
                            //if both valid and then make if statement to see if it interseccts
                            if (bullet.Bounds.IntersectsWith(evil.Bounds))
                            {
                                //remove the bullet, enemy, and dispose of both
                                this.Controls.Remove(bullet);
                                this.Controls.Remove(evil);

                                bullet.Dispose();
                                evil.Dispose();

                                //break to make sure program doesnt crash like it did initially
                                break;
                            }
                        }
                    }
                }
            }

            //create a foreach to remove the bullet if it goes off screen
            foreach (Control bullet in this.Controls)
            {
                if (bullet is PictureBox && bullet.Tag != null)
                {
                    //check if its either the right or left one by first checking if it fired
                    if (bullet.Tag.ToString() == "bulletRight" || bullet.Tag.ToString() == "bulletLeft")
                    {
                        if(bullet.Left < 0 || bullet.Left > this.ClientSize.Width)
                        {
                            //if it goes off screen then remove it and dispose of it
                            this.Controls.Remove(bullet);
                            bullet.Dispose();
                        }
                    }
                }
            }


                //FIX THIS!! platform not working
                //works now though?
            //have platform top = to vert speed to create the elevator platform intended
            upPlatform.Top += vertSpeed;

            //set 2 bounds for where it should go and make sure it never exceeds both of them
            if(upPlatform.Top < 232 || upPlatform.Top > 619)
            {
                //have it move up and down according to if it reachs there
                vertSpeed = -vertSpeed;
            }

            //same issue as platform
            //resolved now so perhaps it works now?

            //make sure enemy speed is thhat of the initially set value
            enemy1.Left -= enemySpeed1;

            //make a if statement to see if it exceeds the width and left of the assigned platform it is on
            if (enemy1.Left <=pictureBox2.Left || enemy1.Right >= pictureBox2.Right)
            {
                //decrease the speed so it goes back and fourth with the platform
                enemySpeed1 = -enemySpeed1;
            }

            //rinse and repeat for 2
            enemy2.Left -= enemySpeed2;

            if (enemy2.Left <=pictureBox5.Left || enemy2.Right >= pictureBox5.Right)
            {
                enemySpeed2 = -enemySpeed2;
            }

            //rinse and repeat for 3
            enemy3.Left -= enemySpeed3;

            if (enemy3.Left <=pictureBox7.Left || enemy3.Right  >= pictureBox7.Right)
            {
                enemySpeed3 = -enemySpeed3;
            }

            //if player goes out of bounds, stop game, verify game over and update scoreboard
            if(player1.Top + player1.Height > this.ClientSize.Height + 50)
            {
                gameTimer.Stop();
                GameOver = true;
                txtScore.Text = "Krabby Patties: " + score + Environment.NewLine + "GAME OVER";
            }
            //if player reaches the secret formula but doesnt have all patties
            if (player1.Bounds.IntersectsWith(secretFormula.Bounds) && score != 27)
            {
                txtScore.Text = "Krabby Patties: " + score + Environment.NewLine + "COLLECT ALL PATTIES";     
            }
            //if player reaches secret formula and has all patties, end game and tell them theyve won
            if (player1.Bounds.IntersectsWith(secretFormula.Bounds) && score == 27)
            {
                gameTimer.Stop();
                GameOver = true;
                txtScore.Text = "Krabby Patties: " + score + Environment.NewLine + "YOU WIN";
            }


        }

        //create a key down to set each key for each task
        private void KeyIsDown(object sender, KeyEventArgs e)
        {
            //arrow key for left with left true and facing right false
            if(e.KeyCode == Keys.Left)
            {
                goLeft = true;
                facingRight = false;
            }
            //arrow key for right with right and facing true true
            if (e.KeyCode == Keys.Right)
            {
                goRight = true;
                facingRight = true;
            }
            //space bar for jumping makes jumping true and have set initially to false so it doesnt get spammed
            if(e.KeyCode == Keys.Space && jumping == false)
            {
                jumping = true;
            }
            //if key f pressed, redirect to shootbullet void
            if (e.KeyCode == Keys.F)
            {
                ShootBullet();
            }

        }

        //create a key up to complement key down 
        private void KeyIsUp(object sender, KeyEventArgs e)
        {
            //make keys for right, left and jump
            if(e.KeyCode == Keys.Left)
            {
                goLeft = false;
            }
            if(e.KeyCode == Keys.Right)
            {
                goRight = false;
            }
            if(jumping == true)
            {
                jumping = false;
            }
            //restart game once game over is true
            if (e.KeyCode == Keys.Enter && GameOver == true)
            {
                RestartGame();
            }
        }

        //add a form shown as when they control label was created, the keys were messed up
        private void Form1_Shown(object sender, EventArgs e)
        {
            //by adding focus, the form gets the key controls when game starts 
            this.Focus();
        }

        //create a label for control
        private void lblControl_Click(object sender, EventArgs e)
        {
            //stop game timer, show message and start game again
            gameTimer.Stop();

            MessageBox.Show("CONTROLS \n\n\n\nLeft Arrow = Move Left\n\nRight Arrow = Move Right\n\nSpace Bar = Jump\n\nF = Shoot\n\n");

            gameTimer.Start();

            //implement control and focus to make sure control is given back to game after message box closes
            this.ActiveControl = null;
            this.Focus();

        }


        //create a void to shoot the bullet
        private void ShootBullet()
        {
            //create picturebox, set colour and make size
            PictureBox bullet = new PictureBox();
            bullet.BackColor = Color.Black;
            bullet.Size = new Size(15, 5);

            //have set to fire in the middle of players picture
            bullet.Top = player1.Top + player1.Height / 2;

            //if facing right, create a tag for bulletright and face players right
            if(facingRight == true)
            {
                bullet.Left = player1.Right;
                bullet.Tag = "bulletRight";
            }
            else
            {
                //vice versa for the left
                bullet.Left = player1.Left - player1.Width;
                bullet.Tag = "bulletLeft";
            }

            //add the controls for bullet and bring it up the to the screen
            this.Controls.Add(bullet);
            bullet.BringToFront();

        }

        //create a void for when the game is restarted
        private void RestartGame() 
        {
            //set everything to false and score to 0
            jumping = false;
            goLeft = false;
            goRight = false;
            GameOver = false;
            score = 0;

            //update scoreboard
            txtScore.Text = "Krabby Patties: " + score;

            //make coins visible again
            foreach (Control x in this.Controls) 
            { 
                if(x is PictureBox && x.Visible == false) 
                {
                    x.Visible = true;
                }
            }

            //reset initial positions for player, platform and enemies
            player1.Left = 69;
            player1.Top = 673;


            enemy1.Left = 355;
            enemy2.Left = 453;
            enemy3.Left = 270;

            upPlatform.Top = 584;

            //start game timer again
            gameTimer.Start();
       



        }

    }
}
