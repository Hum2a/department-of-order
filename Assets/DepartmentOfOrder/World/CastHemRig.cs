using UnityEngine;

namespace Veyr
{
    // Two weighted, virtual paper folds. They are independent of the foot solver.
    public sealed class CastHemRig : MonoBehaviour
    {
        public int cut;
        public Transform front,back;
        public SkinnedMeshRenderer surface;
        public Bounds originalBounds;
        float last=-1;
        public void Apply(float gaitWeight)
        {
            float motion=CastHemPlan.Motion(gaitWeight);
            if(last==motion)return;
            last=motion;
            var p=CastHemPlan.Of(cut);
            front.localPosition=new Vector3(0,0,p.Front*motion);
            back.localPosition=new Vector3(0,0,-p.Back*motion);
            front.localScale=back.localScale=new Vector3(1+p.Width*motion,1,1);
            // Keep resting camera fits unchanged; moving bounds cover both folds.
            var bounds=originalBounds;
            bounds.Expand(new Vector3(bounds.size.x*p.Width*motion,0,2*Mathf.Max(p.Front,p.Back)*motion));
            surface.localBounds=bounds;
        }
    }
}
