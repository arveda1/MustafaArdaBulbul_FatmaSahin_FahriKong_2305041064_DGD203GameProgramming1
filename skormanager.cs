namespace GameFinal
{
    public class ScoreManager
    {
        float scoreTimer;

        public int Score;
        public int MaxScore;

        public void Update(float dt)
        {
            scoreTimer += dt;
            if (scoreTimer >= 1f)
            {
                scoreTimer = 0f;
                Score++;
            }
        }

        public void EnemyPassed()
        {
            Score++;
        }

        public void OnGameOver()
        {
            if (Score > MaxScore)
                MaxScore = Score;
        }

        public void Reset()
        {
            Score = 0;
            scoreTimer = 0f;
        }
    }
}
