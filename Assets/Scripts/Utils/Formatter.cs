using UnityEngine;
public class Formatter
{
    
    public static string RandomPlayerName()
    {
        return "Player_" + Random.Range(1000,9999);
    }
}