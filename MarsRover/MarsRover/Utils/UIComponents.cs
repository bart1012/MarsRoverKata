using Terminal.Gui;

namespace MarsRover
{
    static class UIComponents
    {
        public static List<View> InitalizeMainMenu()
        {
            var gameTitle = new Label()
            {
                Text = " _   _             ___               ___                           \r\n| \\_/ | _   _  _  | o \\ _     _  _  | __|    _  _  ||()|| () _   _ \r\n| \\_/ |/o\\ /_|(c' |   //o\\\\V7/o\\/_| | _| \\V7/o\\/o\\/o|||| ]||/o\\|/ \\\r\n|_| |_|\\_,]L| \\_) |_|\\\\\\_/ V \\( L|  |___|/n\\|_/\\( \\_|L|L| L|\\_/L_n|\r\n                                            L|                     \r\n",
                X = Pos.Center(),
                Y = Pos.Center() - 5

            };

            var userInstructions = new Label()
            {
                Text = "W - Move up | " +
                "S - Move down | " +
                "A - Move right | " +
                "D - Move left",
                X = Pos.Center(),
                Y = Pos.Percent(90)
            };

            var playBtn = new Button()
            {
                Text = "Play",
                Y = Pos.Percent(60),
                X = Pos.Center(),
                IsDefault = true
            };

            var controlsCheckbox = new CheckBox()
            {
                Text = "Use instruction-based input",
                Y = Pos.Bottom(playBtn) + 2,
                X = Pos.Center(),
            };

            return new List<View> { gameTitle, userInstructions, playBtn, controlsCheckbox };

        }
        public static List<View> InitalizeSetUpWindow()
        {
            var startPositionLabel = new Label()
            {
                Text = "Enter starting position",
                X = Pos.Center(),
                Y = Pos.Center()
            };

            var startPositionUserInput = new TextField()
            {
                X = Pos.Center(),
                Y = Pos.Bottom(startPositionLabel) + 1,
                Text = "",
                Height = 1,
                Width = 22,
                Visible = true
            };

            var okBtn = new Button()
            {
                Text = "Ok",
                Y = Pos.Percent(70),
                X = Pos.Center(),
                IsDefault = true
            };

            return new List<View>() { startPositionLabel, startPositionUserInput, okBtn };
        }




    }
}
