using UnityEngine;

namespace SO
{
    [CreateAssetMenu(fileName = "InteractionConfig", menuName = "SO/InteractionConfig")]
    public class InteractionConfig : ScriptableObject
    {
        [Range(0.5f, 15f)]
        public float InteractionDistance = 3f;

        public LayerMask InteractionLayer = ~0;
    }
}