using UnityEngine;

namespace Veyr
{
    // A reusable visual cut with no routes, lights, audio, colliders or scripts
    // per accessory. The family Citizen owns movement across all four cuts.
    public sealed class CastCrowdRig : MonoBehaviour
    {
        public int id;
        public CastHemRig hem;
        public Transform coat,head,left,right,shinL,shinR,footL,footR,armL,armR,handL,handR,eyes;
        public void Bind(Citizen c)
        {
            c.hem=hem;c.coat=coat;c.head=head;c.left=left;c.right=right;c.shinL=shinL;c.shinR=shinR;c.footL=footL;c.footR=footR;
            c.armL=armL;c.armR=armR;c.handL=handL;c.handR=handR;
        }
    }
}
