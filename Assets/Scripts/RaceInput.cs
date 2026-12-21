using UnityEngine;

public static class RaceInput
{
    public static float Throttle(int playerIndex)
    {
        if (playerIndex == 1)
        {
            if (Input.GetKey(KeyCode.W)) return 1f;
            if (Input.GetKey(KeyCode.S)) return -1f;
            return 0f;
        }
        if (Input.GetKey(KeyCode.UpArrow)) return 1f;
        if (Input.GetKey(KeyCode.DownArrow)) return -1f;
        return 0f;
    }

    public static float Steer(int playerIndex)
    {
        if (playerIndex == 1)
        {
            float v = 0f;
            if (Input.GetKey(KeyCode.A)) v -= 1f;
            if (Input.GetKey(KeyCode.D)) v += 1f;
            return v;
        }
        float v2 = 0f;
        if (Input.GetKey(KeyCode.LeftArrow)) v2 -= 1f;
        if (Input.GetKey(KeyCode.RightArrow)) v2 += 1f;
        return v2;
    }

    public static bool PausePressed()
    {
        return Input.GetKeyDown(KeyCode.Escape);
    }
}
