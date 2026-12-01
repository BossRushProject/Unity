using System;
using UnityEngine;

public class BossBaseActivator
{
    public static BossBase CreateBoss(BossSO data)
    {
        if(data == null || data.bossClass == null)
        {
            Debug.Log("SO에 클래스 이름이 안 들어감 혹은 SO를 받지 못함");
            return null;
        }

        try
        {
            Type classType = Type.GetType(data.bossClass); // 타입 가져오기(문자열로 입력된 클래스명으로 가져옴)

            if(classType == null)
            {
                Debug.Log("SO의 className에 해당하는 클래스가 없음");
                return null;
            }

            BossBase result = (BossBase)Activator.CreateInstance(classType); // Activator가 객체 만들어줌 ㄷㄷ;(다음 파라미터부턴 그 클래스의 생성자가 가지는 파라미터)

            return result;
        }
        catch(Exception e)
        {
            Debug.Log(e);
            return null;
        }
    }
}