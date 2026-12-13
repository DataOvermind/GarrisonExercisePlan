/// <summary>跨场景传递的结算数据（静态类，不挂在任何物体上）</summary>
public static class GameResultData
{
    public static bool  isVictory;        // 胜 or 负
    public static int   wavesCleared;     // 守住的波次
    public static int   wavesTotal;       // 总波次
    public static int   kills;            // 击杀数
    public static int   baseHealth;       // 剩余据点血量
    public static int   baseHealthMax;    // 据点最大血量
    //public static float duration;         // 本局用时（秒）
    //public static int   coinsEarned;      // 获得金币

    /// <summary>清空数据，防止上一局残留</summary>
    public static void GameDataReset()
    {
        isVictory = false;
        wavesCleared = 0;
        wavesTotal = 0;
        kills = 0;
        baseHealth = 0;
        baseHealthMax = 0;
        //duration = 0f;
        //coinsEarned = 0;
    }
}