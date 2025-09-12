using System;
using SwinGameSDK;
using CardGames.GameLogic;

namespace CardGames
{
    public class SnapGame
    {
        public static void LoadResources()
        {
            Bitmap cards;
            cards = SwinGame.LoadBitmapNamed("Cards", "Cards.png");

            // Choose the correct cell size (82x110 or 167x250 depending on your image)
            SwinGame.BitmapSetCellDetails(cards, 167, 250, 13, 5, 53);

            // Keep font loading (so text draws correctly)
            SwinGame.LoadFontNamed("GameFont", "ChunkFive-Regular.otf", 12);
        }

        /// <summary>
        /// Respond to the user input -- with requests affecting myGame
        /// </summary>
        /// <param name="myGame">The game object to update in response to events.</param>
        private static void HandleUserInput(Snap myGame)
        {
            //Fetch the next batch of UI interaction
            SwinGame.ProcessEvents();

            if (SwinGame.KeyTyped(KeyCode.vk_SPACE))
            {
                myGame.FlipNextCard();
            }
        }

        /// <summary>
        /// Draws the game to the Window.
        /// </summary>
        /// <param name="myGame">The details of the game -- mostly top card and scores.</param>
        private static void DrawGame(Snap myGame)
        {
            SwinGame.ClearScreen(Color.White);

            // Draw the top card
            Card top = myGame.TopCard;
            if (top != null)
            {
                SwinGame.DrawText("Top Card is " + top.ToString(), Color.RoyalBlue, "GameFont", 0, 20);
                SwinGame.DrawText("Player 1 score: " + myGame.Score(0), Color.RoyalBlue, "GameFont", 0, 30);
                SwinGame.DrawText("Player 2 score: " + myGame.Score(1), Color.RoyalBlue, "GameFont", 0, 40);

                SwinGame.DrawCell(SwinGame.BitmapNamed("Cards"), top.CardIndex, 350, 50);
            }
            else
            {
                SwinGame.DrawText("No card played yet...", Color.RoyalBlue, "GameFont", 0, 20);
            }

            // Draw the back of the cards... to represent the deck
            SwinGame.DrawCell(SwinGame.BitmapNamed("Cards"), 52, 160, 50);

            //Draw onto the screen
            SwinGame.RefreshScreen(60);
        }

        /// <summary>
        /// Updates the game -- it should flip the cards itself once started!
        /// </summary>
        /// <param name="myGame">The game to be updated...</param>
        private static void UpdateGame(Snap myGame)
        {
            myGame.Update(); // just ask the game to do this...
        }

        public static void Main()
        {
            //Open the game window
            SwinGame.OpenGraphicsWindow("Snap!", 860, 500);

<<<<<<< HEAD
            //Load the card images and set their cell details
=======
			//Load the card images and set their cell details
			// Changes should be made
		
>>>>>>> add-player-hit
            LoadResources();

            // Create the game!
            Snap myGame = new Snap();

            //Run the game loop
			//This is my code
            while (false == SwinGame.WindowCloseRequested())
            {
                HandleUserInput(myGame);
                DrawGame(myGame);
                UpdateGame(myGame);
            }
        }
    }
}

tells the game to Start. private static void HandleUserInput(Snap myGame)
{
//Fetch the next batch of UI interaction
SwinGame.ProcessEvents();
if (SwinGame.KeyTyped (KeyCode.vk_SPACE))
{
    myGame.Start();
}
}