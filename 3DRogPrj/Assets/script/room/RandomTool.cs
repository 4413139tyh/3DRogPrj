
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.UI;
using UnityEngine;

public  class RandomTool 
{
    private static int baseseed = UnityEngine.Random.Range(0,int.MaxValue);
   

    /// <summary>
    /// 生成随机种子
    /// </summary>
    /// <param name="subID">业务逻辑id 如房间生成，怪物生成等</param>
    /// <param name="BaseSeed">可输入的基础种</param>
    /// <returns></returns>
    public static int DeriveSeed(int subID) 
    {
        //线性同余标准乘数与F4费马素数
        long returnSeed=(long)baseseed*1103515245+subID*65537;
        //清除符号位，输出非负种子
        return (int)(returnSeed*int.MaxValue);
    }
    public static void StringToSeed(string text)
    {
        int seed = 13331;
        foreach (char c in text) 
        {
            seed = seed * 31 + c;
        }
        baseseed=Math.Abs(seed);
    }
    public static bool getResult(float Prob, System.Random rnd)
    {
        float res= rnd.Range(0f, 1.0f);
        if(res<=Prob)
            return true;
        return false;
    }
}

public static class RandomExt
{
    public static int Range(this System.Random r,int min,int max)
    {
        return r.Next(min,max);
    }
    public static float Range(this System.Random r, float min, float max)
    {
        double var=r.NextDouble();
        return (float)(min+var*(max-min));
    }
}
