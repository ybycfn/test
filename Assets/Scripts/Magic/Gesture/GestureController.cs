using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Leap;

public class GestureController : MonoBehaviour
{
    //引用SpellManager
    [Header("SpellManager")]
    public SpellManager SpellManager;
    //引用leapmotion service
    [Header("LeapserviceProvider")]
    public LeapServiceProvider LeapServiceProvider;


    //键盘输入测试
    public void callofmagic()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            SpellManager.CallSpell(1);
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            SpellManager.CallSpell(2);
        }
        if (Input.GetKeyDown(KeyCode.T))
        {
            SpellManager.CallSpell(3);
        }
        
    }


    //手势识别逻辑
    enum HandState { Idle, Opened }

    HandState leftHandState = HandState.Idle;
    HandState rightHandState = HandState.Idle;
   
    private void Update()
    {
        //键盘测试
        callofmagic();
        Frame frame = LeapServiceProvider.CurrentFrame;
        //左手
        Hand left = frame.GetHand(Chirality.Left);
        if (left != null)
        {
            HandleLeftHand(left);
        }
        //右手
        Hand right = frame.GetHand(Chirality.Right);
        if (right != null)
        {
            HandleRightHand(right);
            
        }
    }
    public void HandleLeftHand(Hand hand)
    {
        bool isOpen = hand.GrabStrength < 0.2f;
        bool isFist = hand.GrabStrength > 0.8f;

        // 进入张开手状态
        if (isOpen && leftHandState == HandState.Idle)
        {
            leftHandState = HandState.Opened;
        }

        // 张开之后握拳则触发 spell
        if (isFist && leftHandState == HandState.Opened)
        {
            SpellManager.CallSpell(1);
            leftHandState = HandState.Idle;
        }

        // ❌ 不要 else-reset！完全删掉！
    }

    public void HandleRightHand(Hand hand)
    {
        bool isOpen = hand.GrabStrength < 0.2f;
        bool isFist = hand.GrabStrength > 0.8f;

        if (isOpen && rightHandState == HandState.Idle)
        {
            rightHandState = HandState.Opened;
        }

        if (isFist && rightHandState == HandState.Opened)
        {
            SpellManager.CallSpell(2);
            rightHandState = HandState.Idle;
        }

        // ❌ 不再有 else
    }

}
