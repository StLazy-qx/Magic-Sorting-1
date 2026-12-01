using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using YG;

namespace Assets.Source.Scripts.Testing
{
    [RequireComponent(typeof(Button))]
    public class ResetProgressButton : MonoBehaviour
    {
        private const string LeaderboardName = "GameLeaderboard";

        [SerializeField] private bool _reloadSceneAfterReset = true;
        [SerializeField] private bool _resetLeaderboard;

        private Button _button;

        private void Awake()
        {
            if (Debug.isDebugBuild == false)
            {
                gameObject.SetActive(false);
                return;
            }

            _button = GetComponent<Button>();
        }

        private void OnEnable()
            => _button?.onClick.AddListener(OnButtonClicked);

        private void OnDisable()
            => _button?.onClick.RemoveListener(OnButtonClicked);

        private void OnButtonClicked()
        {
            //YG2.saves.ResetProgress();

            //if (_resetLeaderboard && YG2.isSDKEnabled)
            //    YG2.SetLeaderboard(LeaderboardName, 0);

            Debug.Log("Прогресс и очки сброшены.");

            //if (_reloadSceneAfterReset)
            //    SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
