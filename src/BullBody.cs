using System.Linq;
using UnityEngine;

namespace BeetleBulls
{
    // Runs on every client: leg swing, head lowering and sounds, driven by the synced position and state.
    public class BullBody : MonoBehaviour
    {
        private BeetleBullAI bull = null!;
        private Transform head = null!;
        private Transform[] legs = null!;
        private Vector3 lastPosition;
        private float stride;
        private int lastStep;
        private int lastState;

        private void Start()
        {
            bull = GetComponent<BeetleBullAI>();
            head = transform.Find("HeadPivot");
            legs = GetComponentsInChildren<Transform>().Where(t => t.name == "LegPivot").ToArray();
            lastPosition = transform.position;

            foreach (var source in new[] { bull.creatureSFX, bull.creatureVoice })
            {
                source.spatialBlend = 1f;
                source.rolloffMode = AudioRolloffMode.Linear;
                source.maxDistance = 35f;
            }
        }

        private void LateUpdate()
        {
            if (Time.deltaTime <= 0f) return;

            float moved = Vector3.Distance(transform.position, lastPosition);
            lastPosition = transform.position;
            if (moved > 3f) moved = 0f; // a warp, not a step

            stride += moved * 2f;
            float swing = moved / Time.deltaTime > 0.2f ? Mathf.Sin(stride) * 25f : 0f;
            for (int i = 0; i < legs.Length; i++)
            {
                // Tripod gait, like a real beetle.
                float side = i % 2 == 0 ? 1f : -1f;
                legs[i].localRotation = Quaternion.Euler(0f, swing * side * 0.8f, 0f);
            }

            int step = Mathf.FloorToInt(stride / Mathf.PI);
            if (step != lastStep)
            {
                lastStep = step;
                bull.creatureSFX.PlayOneShot(Sounds.Clank, 0.5f);
            }

            int state = bull.currentBehaviourStateIndex;
            float nod = state >= 2 ? 25f : 0f; // Warning and Charging
            head.localRotation = Quaternion.Slerp(head.localRotation, Quaternion.Euler(nod, 0f, 0f), 8f * Time.deltaTime);

            if (state == 2 && lastState != 2)
            {
                bull.creatureVoice.PlayOneShot(Sounds.Moo);
                bull.creatureSFX.PlayOneShot(Sounds.Clank);
            }
            lastState = state;
        }
    }
}
