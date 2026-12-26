using UnityEngine;

namespace Veyr
{
    public sealed class Citizen : MonoBehaviour
    {
        public Transform coat, head, left, right, armL, armR;
        public float distance, phase;
        Vector3 start;
        Quaternion facing;
        float clock;
        void Awake() { start = transform.position; facing = transform.rotation; clock = phase; }
        void Update()
        {
            clock += Time.deltaTime;
            float t = clock;
            float stride = 0;
            if (distance > 0)
            {
                const float pace=1.08f;
                float seconds=distance/pace;
                float a = t % ((seconds+.75f)*2);
                bool back = a >= seconds+.75f;
                if (back) a-=seconds+.75f;
                float along = Mathf.Min(seconds,a)*pace;
                float turn = Mathf.SmoothStep(0,180,(a-seconds)/.75f);
                transform.SetPositionAndRotation(start + facing * Vector3.forward * (back ? distance-along : along),
                    facing * Quaternion.Euler(0,(back?180:0)+turn,0));
                stride = Mathf.Sin(along*4.98f)*Mathf.Clamp01((seconds-a)*6)*Mathf.Clamp01(a*6);
            }
            left.localRotation = Quaternion.Euler(stride*24,0,0);
            right.localRotation = Quaternion.Euler(-stride*24,0,0);
            armL.localRotation = Quaternion.Euler(-stride*17-4,0,-6);
            armR.localRotation = Quaternion.Euler(stride*17-6-Mathf.Pow(Mathf.Max(0,Mathf.Cos(t*.83f)),12)*36,0,6);
            coat.localPosition = Vector3.up * (.012f*Mathf.Sin(t*2)+.025f*stride*stride);
            head.localRotation = Quaternion.Euler(Mathf.Sin(t*2)*4,Mathf.Sin(t*.94f)*18,0);
        }
    }
}
