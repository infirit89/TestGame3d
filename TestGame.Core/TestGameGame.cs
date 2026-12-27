using System;
using TestGame.Core.Localization;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using ImGuiNET;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using TestGame.Core.ImGuiIntegration;
using TestGame.Core.Input;
using TestGame.Core.Scene;

namespace TestGame.Core
{
    /// <summary>
    /// The main class for the game, responsible for managing game components, settings, 
    /// and platform-specific configurations.
    /// </summary>
    public class TestGameGame : Game
    {
        // Resources for drawing.
        private GraphicsDeviceManager graphicsDeviceManager;
        
        private SpriteBatch spriteBatch;
        private Texture2D texture2D;
        private SoundEffectInstance soundEffectInstance;
        private Texture2D _ballTexture;
        private SpriteFont _scoreFont;
        private BasicEffect _effect;
        private VertexPositionColor[] _vertices;
        private short[] _indices;
        private Transform _transform = new Transform();
        
        /// <summary>
        /// Indicates if the game is running on a mobile platform.
        /// </summary>
        public readonly static bool IsMobile = OperatingSystem.IsAndroid() || OperatingSystem.IsIOS();

        /// <summary>
        /// Indicates if the game is running on a desktop platform.
        /// </summary>
        public readonly static bool IsDesktop = OperatingSystem.IsMacOS() || OperatingSystem.IsLinux() || OperatingSystem.IsWindows();

        public static InputManager Input { get; private set; }
        public static ImGuiRenderer ImGuiRenderer { get; private set; }
        
        /// <summary>
        /// Initializes a new instance of the game. Configures platform-specific settings, 
        /// initializes services like settings and leaderboard managers, and sets up the 
        /// screen manager for screen transitions.
        /// </summary>
        public TestGameGame()
        {
            graphicsDeviceManager = new GraphicsDeviceManager(this);

            // Share GraphicsDeviceManager as a service.
            Services.AddService(typeof(GraphicsDeviceManager), graphicsDeviceManager);
            if (IsDesktop)
            {
                IsMouseVisible = true;
            }
            
            Window.AllowUserResizing = true;
            Window.ClientSizeChanged += OnResize;
            
            Content.RootDirectory = "Content";

            // Configure screen orientations.
            graphicsDeviceManager.SupportedOrientations = DisplayOrientation.LandscapeLeft | DisplayOrientation.LandscapeRight;
        }

        /// <summary>
        /// Initializes the game, including setting up localization and adding the 
        /// initial screens to the ScreenManager.
        /// </summary>
        protected override void Initialize()
        {
            base.Initialize();

            // Load supported languages and set the default language.
            List<CultureInfo> cultures = LocalizationManager.GetSupportedCultures();
            var languages = new List<CultureInfo>();
            for (int i = 0; i < cultures.Count; i++)
            {
                languages.Add(cultures[i]);
            }

            // TODO You should load this from a settings file or similar,
            // based on what the user or operating system selected.
            var selectedLanguage = LocalizationManager.DEFAULT_CULTURE_CODE;
            LocalizationManager.SetCulture(selectedLanguage);

            Input = new InputManager();
            
            ImGuiRenderer = new ImGuiRenderer(this);
            ImGuiRenderer.RebuildFontAtlas();
        }

        /// <summary>
        /// Loads game content, such as textures and particle systems.
        /// </summary>
        protected override void LoadContent()
        {
            spriteBatch = new SpriteBatch(graphicsDeviceManager.GraphicsDevice);
            texture2D = Content.Load<Texture2D>("bat");
            var soundEffect = Content.Load<SoundEffect>("hit");
            soundEffectInstance = soundEffect.CreateInstance();
            _ballTexture = Content.Load<Texture2D>("ball");
            _scoreFont = Content.Load<SpriteFont>("Fonts/Score");
            
            _effect = new BasicEffect(GraphicsDevice)
            {
                VertexColorEnabled = true,
                View = Matrix.CreateLookAt(new Vector3(0, 0, 5), Vector3.Zero, Vector3.Up),
                Projection = Matrix.CreatePerspectiveFieldOfView(MathHelper.ToRadians(45), GraphicsDevice.Viewport.AspectRatio, 0.1f, 1000f),
                World = _transform.TransformMatrix
            };

            _vertices =
            [
                new(new Vector3(0.5f, 0.5f, 0.0f), Color.Red),
                new(new Vector3(0.5f, -0.5f, 0.0f), Color.Green),
                new(new Vector3(-0.5f, -0.5f, 0.0f), Color.Blue),
                new (new Vector3(-0.5f, 0.5f, 0.0f), Color.White),
            ];

            _indices =
            [
                0, 1, 2,
                2, 3, 0
            ];
            base.LoadContent();
        }

        /// <summary>
        /// Updates the game's logic, called once per frame.
        /// </summary>
        /// <param name="gameTime">
        /// Provides a snapshot of timing values used for game updates.
        /// </param>
        protected override void Update(GameTime gameTime)
        {
            Input.Update(gameTime);
            
            if (Input.Keyboard.IsKeyPressed(Keys.X))
            {
                soundEffectInstance.Volume = 0.05f;
                soundEffectInstance.Play();
            }

            if (Input.Gamepads[0].LeftStick != Vector2.Zero)
            {
                _transform.Position += new Vector3(
                Input.Gamepads[0].LeftStick.X * 0.01f * gameTime.ElapsedGameTime.Milliseconds,
                Input.Gamepads[0].LeftStick.Y * 0.01f * gameTime.ElapsedGameTime.Milliseconds, 0.0f);
            }
            
            if (Input.Keyboard.IsKeyDown(Keys.A))
            {
                _transform.Position -= new Vector3(0.01f * gameTime.ElapsedGameTime.Milliseconds, 0.0f, 0.0f);
            }
            else if (Input.Keyboard.IsKeyDown(Keys.D))
            {
                _transform.Position += new Vector3(0.01f * gameTime.ElapsedGameTime.Milliseconds, 0.0f, 0.0f);
            }
            
            /*if (Input.Keyboard.IsKeyDown(Keys.W))
            {
                _position.Y += 0.01f * gameTime.ElapsedGameTime.Milliseconds;
            }
            else if (Input.Keyboard.IsKeyDown(Keys.S))
            {
                _position.Y -= 0.01f * gameTime.ElapsedGameTime.Milliseconds;
            }
            
            if (Input.Keyboard.IsKeyDown(Keys.Q))
            {
                _position.Z -= 0.01f * gameTime.ElapsedGameTime.Milliseconds;
            }
            else if (Input.Keyboard.IsKeyDown(Keys.E))
            {
                _position.Z += 0.01f * gameTime.ElapsedGameTime.Milliseconds;
            }*/
            
            _transform.UpdateTransformMatrix();
            _effect.World = _transform.TransformMatrix;
            
            base.Update(gameTime);
        }

        /// <summary>
        /// Draws the game's graphics, called once per frame.
        /// </summary>
        /// <param name="gameTime">
        /// Provides a snapshot of timing values used for rendering.
        /// </param>
        protected override void Draw(GameTime gameTime)
        {
            // Clears the screen with the MonoGame orange color before drawing.
            GraphicsDevice.Clear(Color.CornflowerBlue);

            foreach (var pass in _effect.CurrentTechnique.Passes)
            {
                pass.Apply();
                GraphicsDevice.DrawUserIndexedPrimitives(PrimitiveType.TriangleList, _vertices, 0, _vertices.Length, _indices, 0, 2);
                /*GraphicsDevice.DrawUserPrimitives(PrimitiveType.TriangleList, _vertices, 0, 2);*/
            }
            
            spriteBatch.Begin();
            spriteBatch.Draw(texture2D, new Vector2(0, 0), Color.White);
            spriteBatch.Draw(_ballTexture, new Vector2(10, 0), Color.White);
            spriteBatch.DrawString(_scoreFont, "Test test", new Vector2(20, 20), Color.White);
            spriteBatch.End();
            
            ImGuiRenderer.BeforeLayout(gameTime);
            
            ImGui.Begin("Demo Window");  
            ImGui.Text("Hello world!");  
            ImGui.End();
            
            ImGuiRenderer.AfterLayout();

            base.Draw(gameTime);
        }

        private void OnResize(object? sender, EventArgs e)
        {
            _effect.Projection = Matrix.CreatePerspectiveFieldOfView(MathHelper.ToRadians(45),
                GraphicsDevice.Viewport.AspectRatio, 0.1f, 1000f);
        }
    }
}