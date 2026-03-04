using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Linq;

namespace perlin_thrice
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        float[] arrayR = new float[512];
        float[] arrayG = new float[512];
        float[] arrayB = new float[512];
        Texture2D finalMap;
        Texture2D finalMapR;
        Texture2D finalMapG;
        Texture2D finalMapB;

        Texture2D drawn;

        int width = 1800;
        int height = 900;
        int scale = 2;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
            _graphics.PreferredBackBufferHeight = 1080;
            _graphics.PreferredBackBufferWidth = 1920;
        }

        protected override void Initialize()
        {

            // TODO: Add your initialization logic here

            Random rand = new Random();
            int seed = rand.Next();

            arrayR = CreateHashtable(seed, arrayR.Length, MathF.Tau);
            arrayG = CreateHashtable(seed + 1, arrayG.Length, MathF.Tau);
            arrayB = CreateHashtable(seed + 2, arrayB.Length, MathF.Tau);

            finalMap = new Texture2D(GraphicsDevice, width, height);
            finalMapR = new Texture2D(GraphicsDevice, width, height);
            finalMapG = new Texture2D(GraphicsDevice, width, height);
            finalMapB = new Texture2D(GraphicsDevice, width, height);

            drawn = new Texture2D(GraphicsDevice, width, height);
            
            Color[] data = new Color[width * height];
            Color[] dataR = new Color[width * height];
            Color[] dataG = new Color[width * height];
            Color[] dataB = new Color[width * height];

            for (int i = 0; i < width; i++)
            {
                for (int j = 0; j < height; j++)
                {
                    int r = (int)(OctavePerlin(i * scale, j * scale, 1) * 255);
                    int g = (int)(OctavePerlin(i * scale, j * scale, 2) * 255);
                    int b = (int)(OctavePerlin(i * scale, j * scale, 3) * 255);

                    data[j * width + i]  = new Color(r, g, b);
                    dataR[j * width + i] = new Color(r, 0, 0);
                    dataG[j * width + i] = new Color(0, g, 0);
                    dataB[j * width + i] = new Color(0, 0, b);
                }
            }

            finalMap.SetData<Color>(data);
            finalMapR.SetData<Color>(dataR);
            finalMapG.SetData<Color>(dataG);
            finalMapB.SetData<Color>(dataB);

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            // TODO: use this.Content to load your game content here
        }

        int selection;
        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            switch (selection)
            {
                case 1: drawn = finalMapR; break;
                case 2: drawn = finalMapG; break;
                case 3: drawn = finalMapB; break;
                case 4: drawn = finalMap; break;
            }

            if (Keyboard.GetState().GetPressedKeys().Contains(Keys.NumPad1)) selection = 1;
            if (Keyboard.GetState().GetPressedKeys().Contains(Keys.NumPad2)) selection = 2;
            if (Keyboard.GetState().GetPressedKeys().Contains(Keys.NumPad3)) selection = 3;
            if (Keyboard.GetState().GetPressedKeys().Contains(Keys.NumPad4)) selection = 4;

            // TODO: Add your update logic here

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);
            _spriteBatch.Begin();
            _spriteBatch.Draw(drawn, new Rectangle(50, 50, width, height ), Color.White);
            _spriteBatch.End();

            // TODO: Add your drawing code here

            base.Draw(gameTime);
        }

        private double GetHashedValue(double x, double y, double cellSize, int arrayNum) // hashing function
        {
            float[] array = new float[2];

            switch (arrayNum)
            {
                case 1: array = arrayR; break;
                case 2: array = arrayG; break;
                case 3: array = arrayB; break;
            }

            int finalIndexInArray = (int)(x * 5501 + y * 2221 + cellSize + x);
            finalIndexInArray = (int)(array[finalIndexInArray % array.Length] * 6569 + y);
            return array[finalIndexInArray % array.Length];
        }

        private static double Fade(double t)
        {
            return t * t * t * (t * (t * 6 - 15) + 10);
        }

        private static double Lerp(double u, double v, double t)
        {
            return u + t * (v - u);
        }

        private double Perlin(int x, int y, int cellSize, int arrayNum)
        {
            int x0 = (x / cellSize) * cellSize; // find leftBound;
            int x1 = x0 + cellSize; // find rightBound;
            int y0 = (y / cellSize) * cellSize; // find bottomBound;
            int y1 = y0 + cellSize; // find topBound;

            //find the influence vectors
            double g1 = GetHashedValue(x0, y1, cellSize, arrayNum);
            double g2 = GetHashedValue(x1, y1, cellSize, arrayNum);
            double g3 = GetHashedValue(x0, y0, cellSize, arrayNum);
            double g4 = GetHashedValue(x1, y0, cellSize, arrayNum);

            Vector2 v1, v2, v3, v4;
            v1 = v2 = v3 = v4 = new(1, 0);
            v1.Rotate((float)g1);
            v2.Rotate((float)g2);
            v3.Rotate((float)g3);
            v4.Rotate((float)g4);

            //find offset vectors
            Vector2 o1, o2, o3, o4;
            o1 = new Vector2(x - x0, y - y1);
            o2 = new Vector2(x - x1, y - y1);
            o3 = new Vector2(x - x0, y - y0);
            o4 = new Vector2(x - x1, y - y0);

            double d1 = Vector2.Dot(o1, v1);
            double d2 = Vector2.Dot(o2, v2);
            double d3 = Vector2.Dot(o3, v3);
            double d4 = Vector2.Dot(o4, v4);

            double u = Fade((double)x / cellSize % 1);
            double v = Fade((double)y / cellSize % 1);


            double L1 = Lerp(d1, d2, u);
            double L2 = Lerp(d3, d4, u);

            double value = Lerp(L2, L1, v);

            value += 0.7 * cellSize;
            value /= (1.4 * cellSize);
            return value;
        }

        private double OctavePerlin(int x, int y, int arrayNum)
        {
            int cellSize = (int)(128 * (arrayNum + .5f));
            int octaves = 5;
            double total = 0;
            double amplitude = 1;
            double maxValue = 0;  // Used for normalizing result to 0.0 - 1.0
            for (int i = 0; i < octaves; i++)
            {
                total += Perlin(x, y, cellSize, arrayNum) * amplitude;

                maxValue += amplitude;

                amplitude /= 2;
                cellSize /= 2;
            }
            total /= 0.8;
            return total / maxValue;
        }

        private static float[] CreateHashtable(int seed, int length, float maximum)   // generates a table of [512] floats representing a rotation of a vector, used later to generate perlin noise
        {
            float[] final = new float[length];
            Random rand = new Random(seed);
            for (int i = 0; i < length; i++)
            {
                final[i] = rand.NextSingle() * maximum;
            }
            return final;
        }

    }
}
