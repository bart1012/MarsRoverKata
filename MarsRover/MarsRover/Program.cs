using Terminal.Gui;

namespace MarsRover
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Application.Init();
            var mainWindow = new Window()
            {
                Title = "Mars Rover Expedition",
                X = 0,
                Y = 0,
                Width = Dim.Fill(),
                Height = Dim.Fill(),
                ColorScheme = new ColorScheme()
                {
                    Normal = Application.Driver.MakeColor(Color.White, Color.Black),
                    Focus = Application.Driver.MakeColor(Color.Black, Color.Gray),
                    HotNormal = Application.Driver.MakeColor(Color.White, Color.Black),
                    HotFocus = Application.Driver.MakeColor(Color.Black, Color.Gray),
                }
            };
            var gameSetUpWindow = new Window()
            {
                Title = "Mars Rover Expedition",
                X = 0,
                Y = 0,
                Width = Dim.Fill(),
                Height = Dim.Fill(),
                ColorScheme = new ColorScheme()
                {
                    Normal = Application.Driver.MakeColor(Color.White, Color.Black),
                    Focus = Application.Driver.MakeColor(Color.Black, Color.Gray),
                    HotNormal = Application.Driver.MakeColor(Color.White, Color.Black),
                    HotFocus = Application.Driver.MakeColor(Color.Black, Color.Gray),
                }
            };
            var gamePlayWindow = new Window()
            {
                Title = "Mars Rover Expedition",
                X = 0,
                Y = 0,
                Width = Dim.Fill(),
                Height = Dim.Fill(),
                ColorScheme = new ColorScheme()
                {
                    Normal = Application.Driver.MakeColor(Color.White, Color.Black),
                    Focus = Application.Driver.MakeColor(Color.Black, Color.Gray),
                    HotNormal = Application.Driver.MakeColor(Color.White, Color.Black),
                    HotFocus = Application.Driver.MakeColor(Color.Black, Color.Gray),
                }
            };
            var mainMenuComponents = UIComponents.InitalizeMainMenu();
            var setUpMenuComponents = UIComponents.InitalizeSetUpWindow();

            Button playBtn = (Button)mainMenuComponents[2];
            Button okBtn = (Button)setUpMenuComponents[2];

            var roverIcon = new Label()
            {
                Text = "☗",
                X = Pos.Center(),
                Y = Pos.Center()
            };

            mainMenuComponents.ForEach(obj => mainWindow.Add((View)obj));
            setUpMenuComponents.ForEach(obj => gameSetUpWindow.Add((View)obj));

            playBtn.Clicked += () =>
            {
                Application.Top.Remove(mainWindow);
                Application.Top.Add(gameSetUpWindow);
            };

            okBtn.Clicked += () =>
            {
                Application.Top.Remove(gameSetUpWindow);
                gamePlayWindow.Add(roverIcon);
                Application.Top.Add(gamePlayWindow);
                Application.Top.KeyDown += (a) =>
                {
                    gamePlayWindow.RemoveAll();
                    roverIcon.X = roverIcon.X + 1;
                    gamePlayWindow.Add(roverIcon);
                };

            };




            Application.Top.Add(mainWindow);
            Application.Run();
            Application.Shutdown();
        }

        //public class ExampleWindow : Window
        //{
        //    public ExampleWindow()
        //    {


        //        // Create login button



        //    playBtn.Clicked += () =>
        //            {
        //                RemoveAll();
        //    Add(startPositionLabel, startPositionUserInput);
        //};


        //        // Add the views to the Window
        //        Add(playBtn, gameTitle, controlsCheckbox, userInstructions);
        //    }


        //}
    }
}
