using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Veyr
{
    // Clears the street for an ending and puts every light, resident and switch back afterwards.
    public sealed class Backstage
    {
        readonly Quarter q;
        readonly Camera eye;
        readonly List<GameObject> hidden = new List<GameObject>();
        readonly bool[] finals;
        readonly bool pageant, sunOn, fogOn, rainOn;
        readonly Color background, sky, equator, ground, fog, sunColor;
        readonly AmbientMode mode;
        readonly FogMode fogMode;
        readonly float fogDensity, sunPower, near;
        readonly Quaternion sunTurn;
        readonly Light sun;
        readonly LightShadows sunShade;
        readonly ParticleSystem rain;

        public Backstage(Quarter quarter, Camera lens)
        {
            q = quarter; eye = lens;
            background = lens.backgroundColor; near = lens.nearClipPlane;
            mode = RenderSettings.ambientMode; sky = RenderSettings.ambientSkyColor;
            equator = RenderSettings.ambientEquatorColor; ground = RenderSettings.ambientGroundColor;
            fogOn = RenderSettings.fog; fog = RenderSettings.fogColor; fogDensity = RenderSettings.fogDensity; fogMode = RenderSettings.fogMode;
            sun = RenderSettings.sun;
            if (q.sun)
            {
                sunOn = q.sun.enabled; sunColor = q.sun.color; sunPower = q.sun.intensity;
                sunTurn = q.sun.transform.rotation; sunShade = q.sun.shadows;
            }
            foreach (var c in Object.FindObjectsByType<Citizen>(FindObjectsInactive.Exclude)) Hide(c.gameObject);
            Hide(q.transform.Find("Carbon sheet")); Hide(q.transform.Find("Consequences"));
            pageant = q.pageant && q.pageant.activeSelf;
            if (q.pageant) q.pageant.SetActive(false);
            finals = new bool[q.finals.Length];
            for (int i = 0; i < finals.Length; i++)
            {
                if (!q.finals[i]) continue;
                finals[i] = q.finals[i].activeSelf; q.finals[i].SetActive(false);
            }
            var drops = q.transform.Find("Rain");
            rain = drops ? drops.GetComponent<ParticleSystem>() : null;
            if (rain) { var e = rain.emission; rainOn = e.enabled; e.enabled = false; }
        }

        void Hide(Transform t) { if (t) Hide(t.gameObject); }
        void Hide(GameObject g)
        {
            if (!g || !g.activeSelf) return;
            hidden.Add(g); g.SetActive(false);
        }

        public Material RainInk
        {
            get
            {
                if (!rain) return null;
                var r = rain.GetComponent<ParticleSystemRenderer>();
                return r ? r.sharedMaterial : null;
            }
        }

        public void Restore()
        {
            for (int i = 0; i < finals.Length; i++) if (q.finals[i]) q.finals[i].SetActive(finals[i]);
            foreach (var g in hidden) if (g) g.SetActive(true);
            if (rain) { var e = rain.emission; e.enabled = rainOn; }
            if (q.sun)
            {
                q.sun.enabled = sunOn; q.sun.color = sunColor; q.sun.intensity = sunPower;
                q.sun.transform.rotation = sunTurn; q.sun.shadows = sunShade;
            }
            RenderSettings.ambientMode = mode; RenderSettings.ambientSkyColor = sky;
            RenderSettings.ambientEquatorColor = equator; RenderSettings.ambientGroundColor = ground;
            RenderSettings.fog = fogOn; RenderSettings.fogColor = fog; RenderSettings.fogDensity = fogDensity; RenderSettings.fogMode = fogMode;
            RenderSettings.sun = sun;
            if (eye) { eye.backgroundColor = background; eye.nearClipPlane = near; }
            if (q.pageant) q.pageant.SetActive(pageant);
        }
    }
}
