using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace GameFinal
{
    public class Game1 : Game
    {
        GraphicsDeviceManager graphics;
        SpriteBatch spriteBatch;

        Texture2D roadPNG, playerPNG, enemyPNG;

        Player p;
        List<Enemy> enemies;
        EnemySpawner spawner;
        ScoreManager scoreManager;

        int carW, carH;
        float carScale = 0.5f;
        float roadScroll;

        bool gameOver;

        public Game1()
        {
            graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            graphics.PreferredBackBufferWidth = 1600;
            graphics.PreferredBackBufferHeight = 1000;
            graphics.ApplyChanges();

            p = new Player();
            enemies = new List<Enemy>();
            spawner = new EnemySpawner();
            scoreManager = new ScoreManager();

            base.Initialize();
        }

        protected override void LoadContent()
        {
            spriteBatch = new SpriteBatch(GraphicsDevice);

            roadPNG = Content.Load<Texture2D>("road");
            playerPNG = Content.Load<Texture2D>("car_player");
            enemyPNG = Content.Load<Texture2D>("car_enemy");

            carW = (int)(playerPNG.Width * carScale);
            carH = (int)(playerPNG.Height * carScale);

            p.X = graphics.PreferredBackBufferWidth / 2 - carW / 2;
            p.Y = graphics.PreferredBackBufferHeight - carH - 30;
            p.Speed = 600f;
        }

        protected override void Update(GameTime gameTime)
        {
            KeyboardState k = Keyboard.GetState();
            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;

            if (k.IsKeyDown(Keys.Escape)) Exit();

            if (gameOver)
            {
                if (k.IsKeyDown(Keys.R))
                {
                    enemies.Clear();
                    scoreManager.Reset();
                    spawner.Reset();
                    gameOver = false;
                    p.X = graphics.PreferredBackBufferWidth / 2 - carW / 2;
                }
            }
            else
            {
                spawner.Update(dt);

                roadScroll += spawner.EnemySpeed * dt;
                if (roadScroll >= roadPNG.Height) roadScroll = 0;

                if (k.IsKeyDown(Keys.Left) || k.IsKeyDown(Keys.A)) p.X -= p.Speed * dt;
                if (k.IsKeyDown(Keys.Right) || k.IsKeyDown(Keys.D)) p.X += p.Speed * dt;

                if (p.X < 0) p.X = 0;
                if (p.X > graphics.PreferredBackBufferWidth - carW)
                    p.X = graphics.PreferredBackBufferWidth - carW;

                scoreManager.Update(dt);

                Enemy spawned = spawner.TrySpawn(graphics.PreferredBackBufferWidth - carW, carH);
                if (spawned != null) enemies.Add(spawned);

                Rectangle pRect = new Rectangle((int)p.X + 6, (int)p.Y + 3, carW - 12, carH - 6);

                for (int i = 0; i < enemies.Count; i++)
                {
                    enemies[i].Y += spawner.EnemySpeed * dt;

                    Rectangle eRect = new Rectangle(
                        (int)enemies[i].X + 6,
                        (int)enemies[i].Y + 3,
                        carW - 12,
                        carH - 6
                    );

                    if (pRect.Intersects(eRect))
                    {
                        gameOver = true;
                        scoreManager.OnGameOver();
                    }

                    if (enemies[i].Y > graphics.PreferredBackBufferHeight)
                    {
                        enemies.RemoveAt(i);
                        scoreManager.EnemyPassed();
                        i--;
                    }
                }

                Window.Title = "Score: " + scoreManager.Score +
                               " | Max: " + scoreManager.MaxScore +
                               " | Speed: " + (int)spawner.EnemySpeed;
            }

            if (gameOver) Window.Title = "GAME OVER | Press R to Restart";

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Black);

            spriteBatch.Begin();

            spriteBatch.Draw(roadPNG, new Vector2(0, -roadScroll), Color.White);
            spriteBatch.Draw(roadPNG, new Vector2(0, -roadScroll + roadPNG.Height), Color.White);
            spriteBatch.Draw(roadPNG, new Vector2(800, -roadScroll), Color.White);
            spriteBatch.Draw(roadPNG, new Vector2(800, -roadScroll + roadPNG.Height), Color.White);

            foreach (Enemy e in enemies)
            {
                spriteBatch.Draw(enemyPNG, new Vector2(e.X, e.Y), null,
                    Color.White, 0f, Vector2.Zero, carScale, SpriteEffects.None, 0f);
            }

            spriteBatch.Draw(playerPNG, new Vector2(p.X, p.Y), null,
                Color.White, 0f, Vector2.Zero, carScale, SpriteEffects.None, 0f);

            spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}
