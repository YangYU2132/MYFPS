using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RecoilControl : MonoBehaviour
{
    public float X = -3f;
    public float speed = 10;       // 平滑跟随速度
    public float returnSpeed = 6;  // 恢复到0的速度

    private float targetRotation;
    private float currentRotation;
    private float lastApplied;     // 记录上次已应用的旋转，用于计算增量

    // Update is called once per frame
    void Update()
    {
        // 恢复到0，使用 returnSpeed
        targetRotation = Mathf.Lerp(targetRotation, 0, returnSpeed * Time.deltaTime);
        // 平滑跟随
        currentRotation = Mathf.Lerp(currentRotation, targetRotation, speed * Time.deltaTime);

        // 关键修复：用增量方式叠加旋转，不再读取 localEulerAngles
        // 之前 Quaternion.Euler(currentRotation, transform.localEulerAngles.y, 0)
        // 会在 X 轴旋转累积后，localEulerAngles.y 返回错误值（欧拉角歧义），导致视角锁死
        float delta = currentRotation - lastApplied;
        transform.localRotation *= Quaternion.Euler(delta, 0, 0);
        lastApplied = currentRotation;
    }

    public void Fire()
    {
        targetRotation += X;
    }
}
