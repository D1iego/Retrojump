using UnityEngine;
using UnityEngine.UI;

public class VidaBarra : MonoBehaviour
{
    public Image rellenoBarra;
    private RobotMove robotMove;
    private float Full;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        robotMove = FindFirstObjectByType<RobotMove>();
        Full = robotMove ? Mathf.Max(1, robotMove.VidaMax) : 1f;
    }

    // Update is called once per frame
    void Update()
    {
        if (rellenoBarra) rellenoBarra.fillAmount = robotMove ? Mathf.Clamp01(robotMove.Health / Full) : 0f;
    }
}
