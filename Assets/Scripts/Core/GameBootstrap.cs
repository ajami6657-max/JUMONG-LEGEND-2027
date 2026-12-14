using UnityEngine;

namespace JumongLegend.Core
{
    /// <summary>
    /// Minimal startup component for the first playable prototype.
    /// Attach to a GameObject named GameBootstrap in the initial scene.
    /// </summary>
    public sealed class GameBootstrap : MonoBehaviour
    {
        [SerializeField] private bool logStartup = true;

        private void Awake()
        {
            Application.targetFrameRate = 60;
            Screen.sleepTimeout = SleepTimeout.SystemSetting;

            if (logStartup)
            {
                Debug.Log($"Jumong Legend prototype started. Platform: {Application.platform}");
            }
        }
    }
}
