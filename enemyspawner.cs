using System;

namespace GameFinal
{
    public class EnemySpawner
    {
        Random rng = new Random();

        float spawnTimer;
        float spawnEvery = 0.8f;
        float enemySpeed = 500f;

        public float EnemySpeed => enemySpeed;

        public void Update(float dt)
        {
            enemySpeed += 18f * dt;
            if (enemySpeed > 2200f) enemySpeed = 2200f;
            spawnTimer += dt;
        }

        public Enemy TrySpawn(int maxX, int carH)
        {
            if (spawnTimer >= spawnEvery)
            {
                spawnTimer = 0f;

                Enemy e = new Enemy();
                e.X = rng.Next(0, maxX);
                e.Y = -carH;

                if (spawnEvery > 0.25f) spawnEvery -= 0.01f;

                return e;
            }

            return null;
        }

        public void Reset()
        {
            spawnTimer = 0f;
            spawnEvery = 0.8f;
            enemySpeed = 500f;
        }
    }
}
