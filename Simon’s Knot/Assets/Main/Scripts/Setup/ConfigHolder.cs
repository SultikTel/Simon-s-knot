using UnityEngine;

namespace Simon.Configs
{
    public class ConfigHolder : MonoBehaviour
    {
        public static ConfigHolder Instance;
        [SerializeField] private DialoguesConfig _dialoguesConfig;
        public DialoguesConfig DialoguesConfig => _dialoguesConfig;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
        }
    }
}